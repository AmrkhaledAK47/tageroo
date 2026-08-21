using Microsoft.EntityFrameworkCore;
using Npgsql;
using TagerAI.DAL.Data.Context;
using TagerAI.DAL.Data.Models;
using TagerAI.DAL.Data.Models.CRM;
using TagerAI.DAL.Exceptions;
using TagerAI.DAL.Repositories.Catalog;
using TagerAI.DAL.Repositories.CRM;
using TagerAI.DAL.Repositories.Customers;
using TagerAI.DAL.Repositories.FeatureFlags;
using TagerAI.DAL.Repositories.GenericRepository;
using TagerAI.DAL.Repositories.Messaging;
using TagerAI.DAL.Repositories.Orders;
using TagerAI.DAL.Repositories.RefreshTokenRepository;



namespace TagerAI.DAL.UnitOfWork;

public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _context;

    public UnitOfWork(AppDbContext context)
    {
        _context = context;
        Tenants = new GenericRepository<Tenant>(context);
        Users = new GenericRepository<ApplicationUser>(context);
        RefreshTokens = new RefreshTokenRepository(context);
        TenantMemberships  =new GenericRepository<TenantMembership>(context);
        FeatureFlags = new FeatureFlagRepository(context);
        Channels = new ChannelRepository(context);
        ChannelActionDeliveries = new ChannelActionDeliveryRepository(context);
        Conversations = new ConversationRepository(context);
        ConversationTags = new ConversationTagRepository(context);
        Messages = new MessageRepository(context);
        Customers = new CustomerRepository(context);
        CustomerChannels = new CustomerChannelRepository(context);
        Orders = new OrderRepository(context);
        OrderStatusHistories = new OrderStatusHistoryRepository(context);
        OrderDrafts = new OrderDraftRepository(context);
        Categories = new CategoryRepository(context);
        Notifications = new GenericRepository<Notification>(context);
        Products = new ProductRepository(context);
        ProductVariants = new ProductVariantRepository(context);
        ProductVariantSizeStocks = new ProductVariantSizeStockRepository(context);
        ConversationSummaries = new ConversationSummaryRepository(context);
        CustomerInsights = new CustomerInsightRepository(context);
        CustomerTagRelations = new CustomerTagRelationRepository(context);
        ProductEmbeddings = new ProductEmbeddingRepository(context);
    }
    public ICustomerTagRelationRepository CustomerTagRelations { get; }
    public IConversationSummaryRepository ConversationSummaries { get; }
    public ICustomerInsightRepository CustomerInsights { get; }
    public IGenericRepository<Tenant> Tenants { get; }

    public IGenericRepository<ApplicationUser> Users { get; }

    public IRefreshTokenRepository RefreshTokens { get; }

    public IGenericRepository<TenantMembership> TenantMemberships { get; }

    public IFeatureFlagRepository FeatureFlags { get; }
    public IChannelRepository Channels { get; }

    public IChannelActionDeliveryRepository ChannelActionDeliveries { get; }

    public IConversationRepository Conversations { get; }

    public IConversationTagRepository ConversationTags { get; }

    public IMessageRepository Messages { get; }

    public ICustomerRepository Customers { get; }

    public ICustomerChannelRepository CustomerChannels { get; }

    public IOrderRepository Orders { get; }

    public IOrderStatusHistoryRepository OrderStatusHistories { get; }

    public IOrderDraftRepository OrderDrafts { get; }

    public ICategoryRepository Categories { get; }

    public IGenericRepository<Notification> Notifications { get; }

    public IProductRepository Products { get; }

    public IProductVariantRepository ProductVariants { get; }

    public IProductVariantSizeStockRepository ProductVariantSizeStocks { get; }

    public IProductEmbeddingRepository ProductEmbeddings { get; }

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            return await _context.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException exception) when (
            exception.InnerException is PostgresException
            {
                SqlState: PostgresErrorCodes.UniqueViolation,
                ConstraintName: "UX_channels_type_external_account_active"
            })
        {
            throw new ChannelExternalAccountConflictException(exception);
        }
    }

    public async Task<T> ExecuteInTransactionAsync<T>(
        Func<CancellationToken, Task<T>> operation,
        CancellationToken cancellationToken = default)
    {
        await using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);

        try
        {
            var result = await operation(cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
            return result;
        }
        catch
        {
            await transaction.RollbackAsync(cancellationToken);
            throw;
        }
    }
}
