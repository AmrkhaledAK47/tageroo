using FluentValidation.AspNetCore;
using Hangfire;                    
using Hangfire.AspNetCore;
using Hangfire.Dashboard;
using Hangfire.PostgreSql;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Scalar.AspNetCore;
using Serilog;
using System.Text;
using System.Threading.RateLimiting;
using TagerAI.API.Authorization;  
using TagerAI.API.BackgroundServices;
using TagerAI.API.Hubs;
using TagerAI.API.Middleware;
using TagerAI.API.ServiceExtensions;
using TagerAI.API.Validators;
using TagerAI.BLL.Extensions;
using TagerAI.BLL.Jobs;
using TagerAI.BLL.Jobs.AIMemorySweepJob;
using TagerAI.BLL.ServiceExtension;
using TagerAI.BLL.Services;
using TagerAI.BLL.Services.Channels.Interfaces;
using TagerAI.BLL.Services.Email;
using TagerAI.BLL.Services.Notifications;
using TagerAI.Common.Config;
using TagerAI.Common.Constants;
using TagerAI.Common.GeneralResult;
using TagerAI.DAL.Data.Context;
using TagerAI.DAL.SeedDataProvider;
using TagerAI.DAL.ServiceExtension;

namespace TagerAI.API;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);
        builder.Host.UseSerilog((context, services, configuration) => configuration
            .ReadFrom.Configuration(context.Configuration)
            .ReadFrom.Services(services)
            .Enrich.FromLogContext());

        builder.AddServiceDefaults();
        builder.AddTagerAiDistributedCache();

        builder.Services.AddDAL(builder.Configuration);
        builder.Services.AddApiIdentity();
        builder.Services.AddBLL(builder.Configuration);
        builder.AddTagerAiAgentRuntime();
        builder.Services.AddMemoryCache();
        builder.Services.AddSignalR();
        builder.Services.AddScoped<IInboxHubService, InboxHubService>();
        builder.Services.AddScoped<INotificationBroadcaster, NotificationBroadcaster>();
        var devTools = builder.Configuration
            .GetSection(DevToolsOptions.SectionName)
            .Get<DevToolsOptions>() ?? new DevToolsOptions();
        var disableBackgroundServices =
            builder.Environment.IsDevelopment() &&
            devTools.Enabled &&
            devTools.DisableBackgroundServices;

        if (!disableBackgroundServices)
        {
            // Register 5 concurrent WebhookDeliveryWorker instances for bounded parallelism.
            // LeaseNextAsync uses an optimistic CAS UPDATE (status + lease_expires_at guard),
            // making concurrent lease attempts collision-safe — only one worker wins per row.
            for (var i = 0; i < 5; i++)
            {
                builder.Services.AddHostedService<WebhookDeliveryWorker>();
            }
            builder.Services.AddHostedService<ChannelActionDeliveryWorker>();
            builder.Services.AddHostedService<ChannelTokenRefreshWorker>();
        }

  
        var hangfireConnectionString = builder.Configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string 'DefaultConnection' was not found for Hangfire.");

        builder.Services.AddHangfire(config => config
            .SetDataCompatibilityLevel(CompatibilityLevel.Version_180)
            .UseSimpleAssemblyNameTypeSerializer()
            .UseRecommendedSerializerSettings()
            .UsePostgreSqlStorage(pgOptions => pgOptions.UseNpgsqlConnection(hangfireConnectionString)));

       
        if (!disableBackgroundServices)
        {
            builder.Services.AddHangfireServer(options =>
            {
                // Hangfire pulls jobs from queues in this exact array order — "high" is drained
                // before "medium", which is drained before "low". This gives real-time reply
                // suggestions priority over background analysis jobs, per SYS-18's AC.
                // "default" stays as a safety-net fallback for anything without an explicit [Queue] attribute.
                options.Queues = new[] { "high", "medium", "low", "default" };
            });
        }

        var jwtSettings = builder.Configuration.GetSection("JwtSettings");
        var secretKey = jwtSettings["SecretKey"]
            ?? throw new InvalidOperationException("JwtSettings:SecretKey was not found.");
        if (string.IsNullOrWhiteSpace(secretKey) || Encoding.UTF8.GetByteCount(secretKey) < 32)
        {
            throw new InvalidOperationException("JwtSettings:SecretKey must contain at least 32 bytes.");
        }

        builder.Services
    .AddAuthentication(options =>
    {
        // Force JWT as the default for everything
        options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
        options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
        options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
    })
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtSettings["Issuer"],
            ValidAudience = jwtSettings["Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey)),
            ClockSkew = TimeSpan.Zero,
            RoleClaimType = "platform_role"
        };

        options.Events = new JwtBearerEvents
        {
            OnMessageReceived = context =>
            {
                var accessToken = context.Request.Query["access_token"];
                var path = context.HttpContext.Request.Path;

                if (!string.IsNullOrWhiteSpace(accessToken) &&
                    (
                        path.StartsWithSegments("/hubs/inbox") ||
                        path.StartsWithSegments("/hubs/notifications") ||
                        path.StartsWithSegments("/hangfire") 
                    ))
                {
                    context.Token = accessToken;
                }

                return Task.CompletedTask;
            }
        };
    });
        // IP-based rate limiting for auth endpoints
        // 5 requests per 15 minutes per IP not user acc 
        builder.Services.AddRateLimiter(options =>
        {
            options.AddPolicy("auth-ip-limit", httpContext =>
                RateLimitPartition.GetFixedWindowLimiter(
                    partitionKey: httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown",
                    factory: _ => new FixedWindowRateLimiterOptions
                    {
                        PermitLimit = 5,
                        Window = TimeSpan.FromMinutes(15),
                        QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
                        QueueLimit = 0
                    }));

            //Return 429 with our standard error format when rate limit hit
            options.OnRejected = async (context, cancellationToken) =>
            {
                context.HttpContext.Response.StatusCode = StatusCodes.Status429TooManyRequests;
                await context.HttpContext.Response.WriteAsJsonAsync(
                    GeneralResult<bool>.Fail(
                        Errors.Validation("Too many requests. Please try again later.", "RateLimitExceeded")),
                    cancellationToken);
            };
        });


        builder.Services.AddAuthorization();
        builder.Services.AddScoped<IHmacValidator, HmacValidator>();
        builder.Services.AddControllers();
        builder.Services.AddFluentValidationAutoValidation();
        builder.Services.Configure<ApiBehaviorOptions>(options =>
        {
            options.InvalidModelStateResponseFactory = context =>
            {
                var code = ResolveInvalidRequestCode(context.HttpContext.Request.Path);

                var errors = context.ModelState
                    .SelectMany(modelStateEntry =>
                        modelStateEntry.Value?.Errors?.Select(modelError => modelError)
                        ?? Enumerable.Empty<Microsoft.AspNetCore.Mvc.ModelBinding.ModelError>())
                    .Select(modelError =>
                        Errors.Validation(
                            string.IsNullOrWhiteSpace(modelError.ErrorMessage)
                                ? "One or more validation errors occurred."
                                : modelError.ErrorMessage,
                            code));

                return new BadRequestObjectResult(GeneralResult<bool>.Fail(errors));
            };
        });
        builder.Services.AddOpenApi();

        builder.Services.AddCors(options =>
        {
            var allowedOrigins = builder.Configuration
                .GetSection("Cors:AllowedOrigins")
                .Get<string[]>()?
                .Where(origin => !string.IsNullOrWhiteSpace(origin))
                .ToArray() ?? [];

            if (allowedOrigins.Length == 0)
            {
                throw new InvalidOperationException("At least one Cors:AllowedOrigins entry must be configured.");
            }

            options.AddPolicy("AllowAngular", policy =>
            {
                policy
                    .WithOrigins(allowedOrigins)
                    .AllowAnyHeader()
                    .AllowAnyMethod()
                    .AllowCredentials();
            });
        });

        var app = builder.Build();

        app.MapDefaultEndpoints();
        app.UseExceptionHandlingMiddleware();

        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();
            app.MapScalarApiReference();
        }

        app.UseHttpsRedirection();
        app.UseCors("AllowAngular");
        app.UseAuthentication();
        app.UseCurrentTenant();
        app.UseAuthorization();
        app.MapAiDiagnostics();
        app.MapTagerAiAgentDevTools();



        //app.MapHangfireDashboard("/hangfire", new()
        //{
        //    Authorization = new[] { new HangfireDashboardAuthorizationFilter() }
        //});
        app.MapHangfireDashboard("/hangfire", new ()
        {
            Authorization = new[] { new HangfireDashboardAuthorizationFilter() },

            // Without this, Hangfire disables action buttons (Trigger now, Retry, Delete)
            // by default even for authorized admins — it's a separate write-permission check.
            IsReadOnlyFunc = context =>
                !(context.GetHttpContext().User?.Identity?.IsAuthenticated == true
                  && context.GetHttpContext().User.IsAdmin())
        });
        RecurringJob.AddOrUpdate<IAiMemoryDailySweepJob>(
        "ai-memory-daily-sweep",
        job => job.RunAsync(CancellationToken.None),
        Cron.Daily);
        RecurringJob.AddOrUpdate<IHangfireHealthMonitorJob>(
            "hangfire-dead-letter-monitor",
            job => job.CheckDeadLetterThresholdAsync(CancellationToken.None),
            "*/15 * * * *");

        if (app.Configuration.GetValue<bool>("Database:ApplyMigrationsOnStartup"))
        {
            using var scope = app.Services.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            dbContext.Database.Migrate();
        }

        if (app.Configuration.GetValue<bool>("SeedData:Enabled"))
        {
            SeedDataProvider.SeedAsync(app.Services).GetAwaiter().GetResult();
        }

        app.MapControllers();
        app.MapHub<InboxHub>("/hubs/inbox");
        app.MapHub<NotificationHub>("/hubs/notifications");

        // Map Health Check Endpoints for ACA Probes

        // 1. Liveness: Is the process running? (No external dependencies)
        app.MapHealthChecks("/health/live", new HealthCheckOptions
        {
            Predicate = r => false // Evaluates no registered checks, just returns 200 OK
        });

        // 2. Readiness: Can the app serve traffic? (Checks DB, etc.)
        app.MapHealthChecks("/health/ready", new HealthCheckOptions
        {
            Predicate = r => r.Tags.Contains("ready")
        });

        app.Run();
    }

    private static string ResolveInvalidRequestCode(PathString path)
    {
        var value = path.Value?.ToLowerInvariant() ?? string.Empty;

        if (value.Contains("/api/auth/register")) return ErrorCodes.Auth.Register.Request.Invalid;
        if (value.Contains("/api/auth/login")) return ErrorCodes.Auth.Login.Request.Invalid;
        if (value.Contains("/api/auth/refresh")) return ErrorCodes.Auth.Refresh.Request.Invalid;
        if (value.Contains("/api/auth/logout")) return ErrorCodes.Auth.Logout.Request.Invalid;
        if (value.Contains("/api/auth/forgot-password")) return ErrorCodes.Auth.ForgotPassword.Request.Invalid;
        if (value.Contains("/api/auth/reset-password")) return ErrorCodes.Auth.ResetPassword.Request.Invalid;

        // Every other feature: derive a generic code from the route segment
        // instead of silently defaulting to Auth's code.
        var segments = path.Value?.Split('/', StringSplitOptions.RemoveEmptyEntries) ?? [];
        var feature = segments.Length > 1
            ? char.ToUpperInvariant(segments[1][0]) + segments[1][1..]
            : "General";

        return $"{feature}.Request.Invalid";
    }
}