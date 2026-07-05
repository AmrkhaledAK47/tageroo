using System;
using System.Collections.Generic;
using TagerAI.DAL.Data.Models;
using TagerAI.DAL.Data.Models.CRM.Enums;

namespace TagerAI.DAL.Data.SeedData;

public static class CustomerTagRelationSeed
{
    public static readonly List<CustomerTagRelation> Data;

    static CustomerTagRelationSeed()
    {
        Data = new List<CustomerTagRelation>();

        var fixedDate = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero);

        var customers = CustomerSeed.Data;

        for (int i = 0; i < customers.Count; i++)
        {
            var customer = customers[i];
            var isTenant1 = customer.TenantId == TenantSeed.Tenant1Id;

            if (isTenant1)
            {
                if (i % 5 == 0)
                {
                    Data.Add(new CustomerTagRelation
                    {
                        CustomerId = customer.Id,
                        TenantId = TenantSeed.Tenant1Id,
                        TagId = CustomerTagSeed.T1TagVip,
                        Source = CustomerTagSources.Manual,
                        AppliedAt = fixedDate
                    });
                }
                else if (i % 5 == 1)
                {
                    Data.Add(new CustomerTagRelation
                    {
                        CustomerId = customer.Id,
                        TenantId = TenantSeed.Tenant1Id,
                        TagId = CustomerTagSeed.T1TagFrequent,
                        Source = CustomerTagSources.Ai,
                        AiConfidence = 0.950m,
                        AppliedAt = fixedDate
                    });
                }
                else if (i % 5 == 2)
                {
                    Data.Add(new CustomerTagRelation
                    {
                        CustomerId = customer.Id,
                        TenantId = TenantSeed.Tenant1Id,
                        TagId = CustomerTagSeed.T1TagNew,
                        Source = CustomerTagSources.Manual,
                        AppliedAt = fixedDate
                    });
                }
                else if (i % 10 == 3)
                {
                    Data.Add(new CustomerTagRelation
                    {
                        CustomerId = customer.Id,
                        TenantId = TenantSeed.Tenant1Id,
                        TagId = CustomerTagSeed.T1TagRefund,
                        Source = CustomerTagSources.Ai,
                        AiConfidence = 0.820m,
                        AppliedAt = fixedDate
                    });
                }
            }
            else // Tenant 2
            {
                if (i % 5 == 0)
                {
                    Data.Add(new CustomerTagRelation
                    {
                        CustomerId = customer.Id,
                        TenantId = TenantSeed.Tenant2Id,
                        TagId = CustomerTagSeed.T2TagVip,
                        Source = CustomerTagSources.Manual,
                        AppliedAt = fixedDate
                    });
                }
                else if (i % 5 == 1)
                {
                    Data.Add(new CustomerTagRelation
                    {
                        CustomerId = customer.Id,
                        TenantId = TenantSeed.Tenant2Id,
                        TagId = CustomerTagSeed.T2TagFrequent,
                        Source = CustomerTagSources.Ai,
                        AiConfidence = 0.930m,
                        AppliedAt = fixedDate
                    });
                }
                else if (i % 5 == 2)
                {
                    Data.Add(new CustomerTagRelation
                    {
                        CustomerId = customer.Id,
                        TenantId = TenantSeed.Tenant2Id,
                        TagId = CustomerTagSeed.T2TagNew,
                        Source = CustomerTagSources.Manual,
                        AppliedAt = fixedDate
                    });
                }
                else if (i % 10 == 3)
                {
                    Data.Add(new CustomerTagRelation
                    {
                        CustomerId = customer.Id,
                        TenantId = TenantSeed.Tenant2Id,
                        TagId = CustomerTagSeed.T2TagInfluencer,
                        Source = CustomerTagSources.Ai,
                        AiConfidence = 0.890m,
                        AppliedAt = fixedDate
                    });
                }
            }
        }
    }
}
