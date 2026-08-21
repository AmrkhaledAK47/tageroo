using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TagerAI.DAL.Data.Configurations.Shared;
using TagerAI.DAL.Data.Models;
using TagerAI.DAL.Data.SeedData;

namespace TagerAI.DAL.Data.Configurations.CRM;

public class CustomerConfiguration : IEntityTypeConfiguration<Customer>
{
    public void Configure(EntityTypeBuilder<Customer> builder)
    {
        builder.ToTable("customers");
        builder.HasKey(customer => customer.Id);
        builder.Property(customer => customer.Id).HasColumnName("id");
        builder.Property(customer => customer.TenantId).HasColumnName("tenant_id");
        builder.Property(customer => customer.Name).HasColumnName("name").HasMaxLength(255);
        builder.Property(customer => customer.Phone).HasColumnName("phone").HasMaxLength(50);
        builder.Property(customer => customer.Email).HasColumnName("email").HasMaxLength(255);
        builder.Property(customer => customer.Address).HasColumnName("address").HasColumnType("text");
        builder.Property(customer => customer.City).HasColumnName("city").HasMaxLength(100);
        builder.Property(customer => customer.Notes).HasColumnName("notes").HasColumnType("text");
        builder.Property(customer => customer.TotalOrders).HasColumnName("total_orders").HasDefaultValue(0);
        builder.Property(customer => customer.LastActiveAt).HasColumnName("last_active_at").HasColumnType("timestamp with time zone");
        builder.Property(customer => customer.DeletedAt).HasColumnName("deleted_at").HasColumnType("timestamp with time zone");
        builder.ConfigureTimestamps();
        builder.HasIndex(customer => customer.TenantId).HasDatabaseName("IX_customers_tenant_id");
        builder.HasIndex(customer => new { customer.TenantId, customer.Phone }).IsUnique().HasDatabaseName("IX_customers_tenant_phone");
        builder.HasIndex(customer => new { customer.TenantId, customer.LastActiveAt }).HasDatabaseName("IX_customers_tenant_last_active_at");
        builder.HasOne(customer => customer.Tenant).WithMany(tenant => tenant.Customers).HasForeignKey(customer => customer.TenantId).OnDelete(DeleteBehavior.Cascade);
        builder.HasQueryFilter("SoftDelete", customer => customer.DeletedAt == null);
        builder.HasData(CustomerSeed.Data);
        builder.Property(x => x.NameSource).HasColumnName("name_source").HasMaxLength(20);
        builder.Property(x => x.PhoneSource).HasColumnName("phone_source").HasMaxLength(20);
        builder.Property(x => x.AddressSource).HasColumnName("address_source").HasMaxLength(20);
        builder.Property(x => x.NotesSource).HasColumnName("notes_source").HasMaxLength(20);
        builder.Property(x => x.NotesEn).HasColumnName("notes_en").HasColumnType("text");
        builder.Property(x => x.NotesAr).HasColumnName("notes_ar").HasColumnType("text");
    }
}
