using TagerAI.DAL.Data.Models;
using TagerAI.DAL.Data.Models.CRM.Enums;

namespace TagerAI.DAL.Data.SeedData;

public static class CustomerTagRelationSeed
{
    public static readonly CustomerTagRelation[] Data =
    [
        Relation("a-cust-1", "tenant-a", "a-ctag-vip", CustomerTagSources.Manual, null),
        Relation("a-cust-2", "tenant-a", "a-ctag-price", CustomerTagSources.Ai, 0.870m),
        Relation("b-cust-1", "tenant-b", "b-ctag-repeat", CustomerTagSources.Manual, null),
        Relation("b-cust-2", "tenant-b", "b-ctag-price", CustomerTagSources.Ai, 0.812m)
    ];

    private static CustomerTagRelation Relation(string customer, string tenant, string tag, string source, decimal? confidence) => new()
    {
        CustomerId = SeedIds.Id(customer),
        TenantId = SeedIds.Id(tenant),
        TagId = SeedIds.Id(tag),
        Source = source,
        AiConfidence = confidence,
        AppliedAt = SeedIds.UpdatedAt
    };
}
