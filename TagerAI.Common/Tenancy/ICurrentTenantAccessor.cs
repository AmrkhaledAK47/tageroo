namespace TagerAI.Common.Tenancy;

public interface ICurrentTenantAccessor
{
    Guid? TenantId { get; }

    Guid? UserId { get; }

    string? TenantRole { get; }

    bool IsTenantFilterSuppressed { get; }

    void SetUser(Guid userId);

    void SetTenant(Guid tenantId, Guid? userId = null, string? tenantRole = null);

    void ClearTenant();

    IDisposable UseUser(Guid userId);

    IDisposable UseTenant(Guid tenantId, Guid? userId = null, string? tenantRole = null);

    IDisposable SuppressTenantFilter();
}
