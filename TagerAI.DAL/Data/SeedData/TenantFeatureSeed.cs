using System;
using System.Collections.Generic;
using TagerAI.DAL.Data.Models;
using TagerAI.DAL.Data.Models.Tenancy.Enums;

namespace TagerAI.DAL.Data.SeedData;

public static class TenantFeatureSeed
{
    public static readonly List<TenantFeature> Data = new()
    {
        // Tenant 1 Features
        new TenantFeature
        {
            Id = DeterministicGuid.Create("t1-feature-ai-replies"),
            TenantId = TenantSeed.Tenant1Id,
            FeatureKey = FeatureKeys.AiReplySuggestions,
            IsEnabled = false,
            Metadata = "{}",
            UpdatedAt = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero)
        },
        new TenantFeature
        {
            Id = DeterministicGuid.Create("t1-feature-ai-extraction"),
            TenantId = TenantSeed.Tenant1Id,
            FeatureKey = FeatureKeys.AiOrderExtraction,
            IsEnabled = false,
            Metadata = "{}",
            UpdatedAt = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero)
        },
        new TenantFeature
        {
            Id = DeterministicGuid.Create("t1-feature-ai-auto-send"),
            TenantId = TenantSeed.Tenant1Id,
            FeatureKey = FeatureKeys.AiAutoSend,
            IsEnabled = false,
            Metadata = "{}",
            UpdatedAt = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero)
        },
        new TenantFeature
        {
            Id = DeterministicGuid.Create("t1-feature-ai-profile"),
            TenantId = TenantSeed.Tenant1Id,
            FeatureKey = FeatureKeys.AiProfileBuilding,
            IsEnabled = false,
            Metadata = "{}",
            UpdatedAt = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero)
        },
        new TenantFeature
        {
            Id = DeterministicGuid.Create("t1-feature-ai-tagging"),
            TenantId = TenantSeed.Tenant1Id,
            FeatureKey = FeatureKeys.AiAutoTagging,
            IsEnabled = false,
            Metadata = "{}",
            UpdatedAt = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero)
        },
        new TenantFeature
        {
            Id = DeterministicGuid.Create("t1-feature-kanban"),
            TenantId = TenantSeed.Tenant1Id,
            FeatureKey = FeatureKeys.KanbanBoard,
            IsEnabled = true,
            Metadata = "{}",
            UpdatedAt = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero)
        },
        new TenantFeature
        {
            Id = DeterministicGuid.Create("t1-feature-csv"),
            TenantId = TenantSeed.Tenant1Id,
            FeatureKey = FeatureKeys.CsvExport,
            IsEnabled = true,
            Metadata = "{}",
            UpdatedAt = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero)
        },

        // Tenant 2 Features
        new TenantFeature
        {
            Id = DeterministicGuid.Create("t2-feature-ai-replies"),
            TenantId = TenantSeed.Tenant2Id,
            FeatureKey = FeatureKeys.AiReplySuggestions,
            IsEnabled = false,
            Metadata = "{}",
            UpdatedAt = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero)
        },
        new TenantFeature
        {
            Id = DeterministicGuid.Create("t2-feature-ai-extraction"),
            TenantId = TenantSeed.Tenant2Id,
            FeatureKey = FeatureKeys.AiOrderExtraction,
            IsEnabled = false,
            Metadata = "{}",
            UpdatedAt = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero)
        },
        new TenantFeature
        {
            Id = DeterministicGuid.Create("t2-feature-ai-auto-send"),
            TenantId = TenantSeed.Tenant2Id,
            FeatureKey = FeatureKeys.AiAutoSend,
            IsEnabled = false,
            Metadata = "{}",
            UpdatedAt = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero)
        },
        new TenantFeature
        {
            Id = DeterministicGuid.Create("t2-feature-ai-profile"),
            TenantId = TenantSeed.Tenant2Id,
            FeatureKey = FeatureKeys.AiProfileBuilding,
            IsEnabled = false,
            Metadata = "{}",
            UpdatedAt = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero)
        },
        new TenantFeature
        {
            Id = DeterministicGuid.Create("t2-feature-ai-tagging"),
            TenantId = TenantSeed.Tenant2Id,
            FeatureKey = FeatureKeys.AiAutoTagging,
            IsEnabled = false,
            Metadata = "{}",
            UpdatedAt = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero)
        },
        new TenantFeature
        {
            Id = DeterministicGuid.Create("t2-feature-kanban"),
            TenantId = TenantSeed.Tenant2Id,
            FeatureKey = FeatureKeys.KanbanBoard,
            IsEnabled = true,
            Metadata = "{}",
            UpdatedAt = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero)
        },
        new TenantFeature
        {
            Id = DeterministicGuid.Create("t2-feature-csv"),
            TenantId = TenantSeed.Tenant2Id,
            FeatureKey = FeatureKeys.CsvExport,
            IsEnabled = true,
            Metadata = "{}",
            UpdatedAt = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero)
        }
    };
}
