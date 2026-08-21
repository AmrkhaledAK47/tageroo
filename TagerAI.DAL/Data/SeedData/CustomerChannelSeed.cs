using TagerAI.DAL.Data.Models;
using TagerAI.DAL.Data.Models.Messaging.Enums;

namespace TagerAI.DAL.Data.SeedData;

public static class CustomerChannelSeed
{
    public static readonly CustomerChannel[] Data =
    [
        Channel("a-cc-1", "tenant-a", "a-cust-1", "ig_user_a_001", "@nourhan_x"),
        Channel("a-cc-2", "tenant-a", "a-cust-2", "ig_user_a_002", "@menna_shops"),
        Channel("a-cc-3", "tenant-a", "a-cust-3", "ig_user_a_003", "@aya.g"),
        Channel("a-cc-4", "tenant-a", "a-cust-4", "ig_user_a_004", "@dina_alex"),
        Channel("a-cc-5", "tenant-a", "a-cust-5", "ig_user_a_005", "@heba_old"),
        Channel("b-cc-1", "tenant-b", "b-cust-1", "ig_user_b_001", "@karim.streetwear"),
        Channel("b-cc-2", "tenant-b", "b-cust-2", "ig_user_b_002", "@youssef_h"),
        Channel("b-cc-3", "tenant-b", "b-cust-3", "ig_user_b_003", "@malak.fit"),
        Channel("b-cc-4", "tenant-b", "b-cust-4", "ig_user_b_004", "@farida_old"),
        Channel("c-cc-1", "tenant-c", "c-cust-1", "ig_user_c_001", "@rana.access")
    ];

    private static CustomerChannel Channel(string id, string tenant, string customer, string externalId, string username) => new()
    {
        Id = SeedIds.Id(id),
        TenantId = SeedIds.Id(tenant),
        CustomerId = SeedIds.Id(customer),
        ChannelType = ChannelTypes.Instagram,
        ExternalChannelId = externalId,
        Username = username,
        CreatedAt = SeedIds.CreatedAt
    };
}
