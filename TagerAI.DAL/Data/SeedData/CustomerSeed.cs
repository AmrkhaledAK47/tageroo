using TagerAI.DAL.Data.Models;

namespace TagerAI.DAL.Data.SeedData;

public static class CustomerSeed
{
    public static readonly Customer[] Data =
    [
        Customer("a-cust-1", "tenant-a", "Nourhan Ali", "+20 100 555 1122", "nourhan.ali@example.com", "12 Abbas El Akkad, Nasr City", "Cairo", "VIP customer, likes black dresses.", 3, null),
        Customer("a-cust-2", "tenant-a", "Menna Samir", "+20 101 888 7744", null, "18 Syria St, Mohandessin", "Giza", "Price sensitive.", 1, null),
        Customer("a-cust-3", "tenant-a", "Aya Gamal", null, null, null, null, null, 0, null),
        Customer("a-cust-4", "tenant-a", "Dina Adel", "+20 122 444 8899", "dina@example.com", "Smouha", "Alexandria", null, 2, null),
        Customer("a-cust-5", "tenant-a", "Heba Mostafa", "+20 155 123 4567", null, "Haram", "Giza", "Soft deleted customer.", 0, SeedIds.DeletedAt),
        Customer("b-cust-1", "tenant-b", "Karim Salah", "+20 100 555 1122", "karim.s@example.com", "90 Road 9, Maadi", "Cairo", "Same phone as Tenant A customer by design.", 2, null),
        Customer("b-cust-2", "tenant-b", "Youssef Hany", "+20 111 222 3399", null, "Stanley", "Alexandria", null, 1, null),
        Customer("b-cust-3", "tenant-b", "Malak Omar", null, null, null, null, null, 0, null),
        Customer("b-cust-4", "tenant-b", "Farida Nader", "+20 120 777 4455", "farida@example.com", "Dokki", "Giza", "Soft deleted customer.", 0, SeedIds.DeletedAt),
        Customer("c-cust-1", "tenant-c", "Rana Fouad", "+20 102 444 1010", null, "Gleem", "Alexandria", null, 0, null)
    ];

    private static Customer Customer(string id, string tenant, string? name, string? phone, string? email, string? address, string? city, string? notes, int totalOrders, DateTimeOffset? deletedAt) => new()
    {
        Id = SeedIds.Id(id),
        TenantId = SeedIds.Id(tenant),
        Name = name,
        Phone = phone,
        Email = email,
        Address = address,
        City = city,
        Notes = notes,
        TotalOrders = totalOrders,
        LastActiveAt = deletedAt is null ? SeedIds.UpdatedAt.AddHours(-2) : SeedIds.DeletedAt.AddDays(-1),
        DeletedAt = deletedAt,
        CreatedAt = SeedIds.CreatedAt,
        UpdatedAt = SeedIds.UpdatedAt
    };
}
