namespace TagerAI.API.Hubs;

internal static class InboxHubGroups
{
    internal static string ForTenant(Guid tenantId)
    {
        return $"tenant-{tenantId}";
    }
}
