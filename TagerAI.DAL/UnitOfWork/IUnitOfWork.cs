using TagerAI.DAL.Data.Models;
using TagerAI.DAL.Repositories.Catalog;
using TagerAI.DAL.Repositories.CRM;
using TagerAI.DAL.Repositories.Customers;
using TagerAI.DAL.Repositories.FeatureFlags;
using TagerAI.DAL.Repositories.GenericRepository;
using TagerAI.DAL.Repositories.Messaging;
using TagerAI.DAL.Repositories.Orders;
using TagerAI.DAL.Repositories.RefreshTokenRepository;

namespace TagerAI.DAL.UnitOfWork;

public interface IUnitOfWork
{
    IGenericRepository<Tenant> Tenants { get; }

    IGenericRepository<ApplicationUser> Users { get; }

    IRefreshTokenRepository RefreshTokens { get; }

    IChannelRepository Channels { get; }

    IChannelActionDeliveryRepository ChannelActionDeliveries { get; }

    IConversationRepository Conversations { get; }

    IConversationTagRepository ConversationTags { get; }

    IMessageRepository Messages { get; }

    IGenericRepository<TenantMembership> TenantMemberships {  get; }

    IFeatureFlagRepository FeatureFlags { get; }
    ICustomerRepository Customers { get; }

    ICustomerChannelRepository CustomerChannels { get; }

    IOrderRepository Orders { get; }

    IOrderStatusHistoryRepository OrderStatusHistories { get; }

    IOrderDraftRepository OrderDrafts { get; }

    ICategoryRepository Categories { get; }

    IGenericRepository<Notification> Notifications { get; }

    IProductRepository Products { get; }

    IProductVariantRepository ProductVariants { get; }

    IProductVariantSizeStockRepository ProductVariantSizeStocks { get; }
    ICustomerTagRelationRepository CustomerTagRelations { get; }

    IProductEmbeddingRepository ProductEmbeddings { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);

    Task<T> ExecuteInTransactionAsync<T>(
        Func<CancellationToken, Task<T>> operation,
        CancellationToken cancellationToken = default);
    IConversationSummaryRepository ConversationSummaries { get; }
    ICustomerInsightRepository CustomerInsights { get; }
}
