using System;
using System.Collections.Generic;
using TagerAI.DAL.Data.Models;
using TagerAI.DAL.Data.Models.Messaging.Enums;

namespace TagerAI.DAL.Data.SeedData;

public static class CustomerChannelSeed
{
    public static readonly List<CustomerChannel> Data;

    static CustomerChannelSeed()
    {
        Data = new List<CustomerChannel>();

        var fixedDate = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero);

        var customers = CustomerSeed.Data;

        for (int i = 0; i < customers.Count; i++)
        {
            var customer = customers[i];
            var username = customer.Name != null 
                ? customer.Name.ToLower().Replace(" ", "_").Replace("-", "") 
                : $"user_{customer.Id.ToString().Substring(0, 8)}";

            Data.Add(new CustomerChannel
            {
                Id = DeterministicGuid.Create($"cust-channel-{customer.Id}"),
                TenantId = customer.TenantId,
                CustomerId = customer.Id,
                ChannelType = ChannelTypes.Instagram,
                ExternalChannelId = $"ig_ext_{username}",
                Username = username,
                CreatedAt = fixedDate
            });
        }
    }
}
