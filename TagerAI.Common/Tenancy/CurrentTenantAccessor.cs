namespace TagerAI.Common.Tenancy;

public sealed class CurrentTenantAccessor : ICurrentTenantAccessor
{
    private TenantContextState _state = TenantContextState.Empty;

    public Guid? TenantId => _state.TenantId;

    public Guid? UserId => _state.UserId;

    public string? TenantRole => _state.TenantRole;

    public bool IsTenantFilterSuppressed => _state.IsTenantFilterSuppressed;

    public void SetUser(Guid userId)
    {
        _state = _state with { UserId = userId };
    }

    public void SetTenant(Guid tenantId, Guid? userId = null, string? tenantRole = null)
    {
        _state = _state with
        {
            TenantId = tenantId,
            UserId = userId,
            TenantRole = tenantRole
        };
    }

    public void ClearTenant()
    {
        _state = _state with
        {
            TenantId = null,
            UserId = null,
            TenantRole = null
        };
    }

    public IDisposable UseUser(Guid userId)
    {
        var previous = _state;
        SetUser(userId);

        return new RestoreTenantContext(this, previous);
    }

    public IDisposable UseTenant(Guid tenantId, Guid? userId = null, string? tenantRole = null)
    {
        var previous = _state;
        SetTenant(tenantId, userId, tenantRole);

        return new RestoreTenantContext(this, previous);
    }

    public IDisposable SuppressTenantFilter()
    {
        var previous = _state;
        _state = _state with { IsTenantFilterSuppressed = true };

        return new RestoreTenantContext(this, previous);
    }

    private sealed class RestoreTenantContext : IDisposable
    {
        private readonly CurrentTenantAccessor _accessor;
        private readonly TenantContextState _previous;
        private bool _disposed;

        public RestoreTenantContext(CurrentTenantAccessor accessor, TenantContextState previous)
        {
            _accessor = accessor;
            _previous = previous;
        }

        public void Dispose()
        {
            if (_disposed)
            {
                return;
            }

            _accessor._state = _previous;
            _disposed = true;
        }
    }

    private sealed record TenantContextState(
        Guid? TenantId,
        Guid? UserId,
        string? TenantRole,
        bool IsTenantFilterSuppressed)
    {
        public static readonly TenantContextState Empty = new(null, null, null, false);
    }
}
