using System.Data.Common;
using Microsoft.EntityFrameworkCore.Diagnostics;
using TagerAI.Common.Tenancy;

namespace TagerAI.DAL.Data.Tenancy;

public sealed class TenantConnectionInterceptor : DbConnectionInterceptor
{
    private readonly ICurrentTenantAccessor _currentTenantAccessor;

    public TenantConnectionInterceptor(ICurrentTenantAccessor currentTenantAccessor)
    {
        _currentTenantAccessor = currentTenantAccessor;
    }

    public override void ConnectionOpened(DbConnection connection, ConnectionEndEventData eventData)
    {
        SetTenantSessionContext(connection);
    }

    public override async Task ConnectionOpenedAsync(
        DbConnection connection,
        ConnectionEndEventData eventData,
        CancellationToken cancellationToken = default)
    {
        await SetTenantSessionContextAsync(connection, cancellationToken);
    }

    private void SetTenantSessionContext(DbConnection connection)
    {
        using var command = CreateSessionCommand(connection);
        command.ExecuteNonQuery();
    }

    private async Task SetTenantSessionContextAsync(DbConnection connection, CancellationToken cancellationToken)
    {
        await using var command = CreateSessionCommand(connection);
        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    private DbCommand CreateSessionCommand(DbConnection connection)
    {
        var command = connection.CreateCommand();
        command.CommandText = """
            SELECT
                set_config('app.tenant_id', COALESCE(@tenant_id, ''), false),
                set_config('app.user_id', COALESCE(@user_id, ''), false)
            """;

        var tenantParameter = command.CreateParameter();
        tenantParameter.ParameterName = "tenant_id";
        tenantParameter.Value = (object?)_currentTenantAccessor.TenantId?.ToString() ?? DBNull.Value;
        command.Parameters.Add(tenantParameter);

        var userParameter = command.CreateParameter();
        userParameter.ParameterName = "user_id";
        userParameter.Value = (object?)_currentTenantAccessor.UserId?.ToString() ?? DBNull.Value;
        command.Parameters.Add(userParameter);

        return command;
    }
}
