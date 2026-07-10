using TagerAI.DAL.Data.Context;
using TagerAI.DAL.Data.Models;
using TagerAI.DAL.Repositories.Catalog;
using TagerAI.DAL.Repositories.Customers;
using TagerAI.DAL.Repositories.GenericRepository;
using TagerAI.DAL.Repositories.Messaging;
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
        TenantFeatures = new GenericRepository<TenantFeature>(context);
        Channels = new ChannelRepository(context);
        Conversations = new ConversationRepository(context);
        Messages = new MessageRepository(context);
        Customers = new CustomerRepository(context);
        CustomerChannels = new CustomerChannelRepository(context);
        Orders = new GenericRepository<Order>(context);
        OrderStatusHistories = new GenericRepository<OrderStatusHistory>(context);
        Categories = new CategoryRepository(context);
        Products = new ProductRepository(context);
        ProductVariants = new ProductVariantRepository(context);
        ProductVariantSizeStocks = new ProductVariantSizeStockRepository(context);
    }

    public IGenericRepository<Tenant> Tenants { get; }

    public IGenericRepository<ApplicationUser> Users { get; }

    public IRefreshTokenRepository RefreshTokens { get; }

    public IGenericRepository<TenantMembership> TenantMemberships { get; }

    public IGenericRepository<TenantFeature> TenantFeatures { get; }
    public IChannelRepository Channels { get; }

    public IConversationRepository Conversations { get; }

    public IMessageRepository Messages { get; }

    public ICustomerRepository Customers { get; }

    public ICustomerChannelRepository CustomerChannels { get; }

    public IGenericRepository<Order> Orders { get; }

    public IGenericRepository<OrderStatusHistory> OrderStatusHistories { get; }

    public ICategoryRepository Categories { get; }

    public IProductRepository Products { get; }

    public IProductVariantRepository ProductVariants { get; }

    public IProductVariantSizeStockRepository ProductVariantSizeStocks { get; }

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return _context.SaveChangesAsync(cancellationToken);
    }
}
