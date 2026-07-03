
using FluentValidation.AspNetCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Scalar.AspNetCore;
using Serilog;
using System.Text;
using TagerAI.API.Hubs;
using TagerAI.API.Middleware;
using TagerAI.API.ServiceExtensions;
using TagerAI.API.Validators;
using TagerAI.BLL.ServiceExtension;
using TagerAI.BLL.Services.Channels.Interfaces;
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

        builder.Services.AddDAL(builder.Configuration);
        builder.Services.AddApiIdentity();
        builder.Services.AddBLL(builder.Configuration);
        builder.Services.AddSignalR();
        builder.Services.AddScoped<IInboxHubService, InboxHubService>();

        var jwtSettings = builder.Configuration.GetSection("JwtSettings");
        var secretKey = jwtSettings["SecretKey"]
            ?? throw new InvalidOperationException("JwtSettings:SecretKey was not found.");

        builder.Services
            .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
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
                    ClockSkew = TimeSpan.Zero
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

        var app = builder.Build();

        app.MapDefaultEndpoints();
        app.UseExceptionHandlingMiddleware();

        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();
            app.MapScalarApiReference();
        }

        app.UseHttpsRedirection();

        app.UseAuthentication();
        app.UseAuthorization();

        using (var scope = app.Services.CreateScope())
        {
            var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            dbContext.Database.Migrate();
        }

        SeedDataProvider.SeedAsync(app.Services).GetAwaiter().GetResult();

        app.MapControllers();
        app.MapHub<InboxHub>("/hubs/inbox");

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

        return ErrorCodes.Auth.Request.Invalid;
    }
}
