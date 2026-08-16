using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using TagerAI.Common.Tenancy;
using TagerAI.DAL.Data.Models;
using TagerAI.DAL.Data.Models.CRM;
using TagerAI.DAL.Data.Models.Invitation;
<<<<<<< HEAD
using TagerAI.DAL.Data.Models.Orders;
=======
using TagerAI.DAL.Data.Models.Messaging;
>>>>>>> dev

namespace TagerAI.DAL.Data.Context;

public class AppDbContext : IdentityDbContext<ApplicationUser, IdentityRole<Guid>, Guid>
{
    private readonly ICurrentTenantAccessor _currentTenantAccessor;

    public AppDbContext(DbContextOptions<AppDbContext> options, ICurrentTenantAccessor? currentTenantAccessor = null) : base(options)
    {
        _currentTenantAccessor = currentTenantAccessor ?? new CurrentTenantAccessor();
    }

    public Guid? CurrentTenantId => _currentTenantAccessor.TenantId;

    public bool HasCurrentTenant => _currentTenantAccessor.TenantId.HasValue;

    public Guid TenantFilterTenantId => _currentTenantAccessor.TenantId ?? Guid.Empty;

    public bool IsTenantFilterSuppressed => _currentTenantAccessor.IsTenantFilterSuppressed;

    public DbSet<Tenant> Tenants => Set<Tenant>();

    public DbSet<TenantMembership> TenantMemberships => Set<TenantMembership>();

    public DbSet<TenantFeature> TenantFeatures => Set<TenantFeature>();

    public DbSet<ActivityLog> ActivityLogs => Set<ActivityLog>();

    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();

    public DbSet<Channel> Channels => Set<Channel>();

    public DbSet<ChannelOAuthState> ChannelOAuthStates => Set<ChannelOAuthState>();

    public DbSet<WebhookDelivery> WebhookDeliveries => Set<WebhookDelivery>();

    public DbSet<ChannelActionDelivery> ChannelActionDeliveries => Set<ChannelActionDelivery>();

    public DbSet<Customer> Customers => Set<Customer>();

    public DbSet<CustomerChannel> CustomerChannels => Set<CustomerChannel>();

    public DbSet<CustomerTag> CustomerTags => Set<CustomerTag>();

    public DbSet<CustomerTagRelation> CustomerTagRelations => Set<CustomerTagRelation>();

    public DbSet<ConversationTag> ConversationTags => Set<ConversationTag>();

    public DbSet<ConversationTagRelation> ConversationTagRelations => Set<ConversationTagRelation>();

    public DbSet<Conversation> Conversations => Set<Conversation>();

    public DbSet<Message> Messages => Set<Message>();

    public DbSet<Attachment> Attachments => Set<Attachment>();

    public DbSet<MessageProductAttachment> MessageProductAttachments => Set<MessageProductAttachment>();

    public DbSet<MessageDispatch> MessageDispatches => Set<MessageDispatch>();

    public DbSet<Category> Categories => Set<Category>();

    public DbSet<Product> Products => Set<Product>();

    public DbSet<ProductVariant> ProductVariants => Set<ProductVariant>();

    public DbSet<ProductVariantSizeStock> ProductVariantSizeStocks => Set<ProductVariantSizeStock>();

    public DbSet<ProductEmbedding> ProductEmbeddings => Set<ProductEmbedding>();

    public DbSet<Order> Orders => Set<Order>();

    public DbSet<OrderItem> OrderItems => Set<OrderItem>();

    public DbSet<OrderStatusHistory> OrderStatusHistories => Set<OrderStatusHistory>();


    public DbSet<Notification> Notifications => Set<Notification>();

    public DbSet<Invitation> Invitations => Set<Invitation>();

    public DbSet<OrderDraft> OrderDrafts => Set<OrderDraft>();
<<<<<<< HEAD
    public DbSet<OrderTracking> OrderTrackings => Set<OrderTracking>();

=======
    public DbSet<ConversationSummary> ConversationSummaries => Set<ConversationSummary>();
    public DbSet<CustomerInsight> CustomerInsights => Set<CustomerInsight>();
>>>>>>> dev
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.HasPostgresExtension("vector");
        modelBuilder.ApplyConfigurationsFromAssembly(System.Reflection.Assembly.GetExecutingAssembly());

        ApplyTenantQueryFilters(modelBuilder);
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        var utcNow = DateTimeOffset.UtcNow;

        foreach (var entry in ChangeTracker.Entries<IHasTimestamps>())
        {
            if (entry.State == EntityState.Added)
            {
                if (entry.Entity.CreatedAt == default)
                {
                    entry.Entity.CreatedAt = utcNow;
                }

                entry.Entity.UpdatedAt = utcNow;
            }
            else if (entry.State == EntityState.Modified)
            {
                entry.Property(auditable => auditable.CreatedAt).IsModified = false;
                entry.Entity.UpdatedAt = utcNow;
            }
        }

        foreach (var entry in ChangeTracker.Entries<TenantFeature>())
        {
            if (entry.State is EntityState.Added or EntityState.Modified)
            {
                entry.Entity.UpdatedAt = utcNow;
            }
        }

        foreach (var entry in ChangeTracker.Entries<ActivityLog>())
        {
            if (entry.State == EntityState.Added && entry.Entity.CreatedAt == default)
            {
                entry.Entity.CreatedAt = utcNow;
            }

            if (entry.State is EntityState.Modified or EntityState.Deleted)
            {
                throw new InvalidOperationException("Activity logs are append-only and cannot be modified or deleted.");
            }
        }

        return base.SaveChangesAsync(cancellationToken);
    }

    private void ApplyTenantQueryFilters(ModelBuilder modelBuilder)
    {
        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            var clrType = entityType.ClrType;

            if (clrType is null || !typeof(ITenantScoped).IsAssignableFrom(clrType))
            {
                continue;
            }

            var parameter = Expression.Parameter(clrType, "entity");
            modelBuilder.Entity(clrType)
                .HasQueryFilter("TenantScope", Expression.Lambda(BuildTenantFilterExpression(parameter), parameter));
        }
    }

    private Expression BuildTenantFilterExpression(ParameterExpression parameter)
    {
        var contextExpression = Expression.Constant(this);
        var hasCurrentTenant = Expression.Property(contextExpression, nameof(HasCurrentTenant));
        var tenantFilterTenantId = Expression.Property(contextExpression, nameof(TenantFilterTenantId));
        var isTenantFilterSuppressed = Expression.Property(contextExpression, nameof(IsTenantFilterSuppressed));
        var entityTenantId = Expression.Property(parameter, nameof(ITenantScoped.TenantId));

        return Expression.OrElse(
            isTenantFilterSuppressed,
            Expression.AndAlso(
                hasCurrentTenant,
                Expression.Equal(entityTenantId, tenantFilterTenantId)));
    }

}
