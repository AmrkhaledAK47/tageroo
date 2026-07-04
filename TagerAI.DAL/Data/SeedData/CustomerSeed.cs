using System;
using System.Collections.Generic;
using TagerAI.DAL.Data.Models;

namespace TagerAI.DAL.Data.SeedData;

public static class CustomerSeed
{
    public static readonly List<Customer> Data;

    static CustomerSeed()
    {
        Data = new List<Customer>();

        var fixedDate = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero);

        var namesT1 = new[]
        {
            "Mohammad Al-Masri", "Sarah Davidson", "Tareq Al-Hassan", "Emily Watson", "Yazan Shaker",
            "Jessica Miller", "Aya Jabri", "David Cooper", "Faisal Qudah", "Lina Kanaan",
            "Alexander West", "Nour Haddad", "Sophia Jones", "Bashar Rihani", "Grace Kelly",
            "Zane Malkawi", "Chloe Davis", "Hashem Naber", "Olivia Brown", "Rashed Tarawneh",
            "Hannah Wilson", "Kareem Dajani", "Victoria Taylor", "Rania Abbadi", "Daniel Evans"
        };

        var citiesT1 = new[] { "Amman", "Salt", "Irbid", "Zarqa", "Aqaba", "Amman", "Salt", "Irbid", "Zarqa", "Aqaba" };

        var namesT2 = new[]
        {
            "Laila Khoury", "Marcus Aurelius", "Hani Kaddoura", "Penelope Cruz", "Sami Tuqan",
            "Isabella Rossi", "Rami Al-Hussein", "Charlotte Dubois", "Ziyad Obeidat", "Mona Arafat",
            "Lucas Bernard", "Tala Halaby", "Emma Watson", "Wael Safadi", "Mia Martinez",
            "Hussain Daghestani", "Lily Thomas", "Dina Kawar", "Sophia Smith", "Laith Shubeilat",
            "Amelia Taylor", "Firas Obeidat", "Harper Lee", "Yousef Shawabkeh", "Evelyn Carter"
        };

        var citiesT2 = new[] { "Amman", "Aqaba", "Amman", "Zarqa", "Irbid", "Amman", "Aqaba", "Amman", "Zarqa", "Irbid" };

        // Generate Tenant 1 Customers
        for (int i = 0; i < 25; i++)
        {
            var name = namesT1[i];
            var city = citiesT1[i % citiesT1.Length];
            var phone = $"+96279{i:D7}";
            var email = $"{name.ToLower().Replace(" ", ".").Replace("-", "")}@example.com";
            var address = $"{city}, Street {10 + i}, Bldg {i * 2 + 1}";

            Data.Add(new Customer
            {
                Id = DeterministicGuid.Create($"t1-customer-{i}"),
                TenantId = TenantSeed.Tenant1Id,
                Name = name,
                Phone = phone,
                Email = email,
                Address = address,
                City = city,
                Notes = $"VVIP Customer of Urban Wear from {city}.",
                TotalOrders = 0, // Will be matching the orders seeded later
                LastActiveAt = fixedDate.AddDays(i),
                CreatedAt = fixedDate,
                UpdatedAt = fixedDate
            });
        }

        // Generate Tenant 2 Customers
        for (int i = 0; i < 25; i++)
        {
            var name = namesT2[i];
            var city = citiesT2[i % citiesT2.Length];
            var phone = $"+96278{i:D7}";
            var email = $"{name.ToLower().Replace(" ", ".").Replace("-", "")}@example.com";
            var address = $"{city}, Street {50 + i}, Bldg {i * 3 + 2}";

            Data.Add(new Customer
            {
                Id = DeterministicGuid.Create($"t2-customer-{i}"),
                TenantId = TenantSeed.Tenant2Id,
                Name = name,
                Phone = phone,
                Email = email,
                Address = address,
                City = city,
                Notes = $"Premium customer of Elegance Accessories from {city}.",
                TotalOrders = 0, // Will match orders seeded later
                LastActiveAt = fixedDate.AddDays(i),
                CreatedAt = fixedDate,
                UpdatedAt = fixedDate
            });
        }
    }
}
