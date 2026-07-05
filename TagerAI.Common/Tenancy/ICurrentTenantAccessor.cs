namespace TagerAI.Common.Tenancy;

public interface ICurrentTenantAccessor
{
    Guid? TenantId { get; }

    Guid? UserId { get; }

    string? TenantRole { get; }

    bool IsTenantFilterSuppressed { get; }

    void SetTenant(Guid tenantId, Guid? userId = null, string? tenantRole = null);

    void ClearTenant();

    IDisposable UseTenant(Guid tenantId, Guid? userId = null, string? tenantRole = null);

    IDisposable SuppressTenantFilter();
}
