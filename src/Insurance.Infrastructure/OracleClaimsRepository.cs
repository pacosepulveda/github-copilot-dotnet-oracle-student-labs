using Insurance.Application;
using Oracle.ManagedDataAccess.Client;
using System.Data.Common;

namespace Insurance.Infrastructure;

public sealed class OracleClaimsRepository(string connectionString) : IClaimsRepository
{
    public async Task<bool> IsHealthyAsync(CancellationToken ct)
    {
        await using var conn = new OracleConnection(connectionString);
        await conn.OpenAsync(ct);
        await using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT 1 FROM dual";
        return Convert.ToInt32(await cmd.ExecuteScalarAsync(ct)) == 1;
    }

    public async Task<Policy?> FindPolicyAsync(long id, CancellationToken ct)
    {
        await using var conn = new OracleConnection(connectionString);
        await conn.OpenAsync(ct);
        await using var cmd = conn.CreateCommand();
        cmd.BindByName = true;
        cmd.CommandText = "SELECT id, policy_number, customer_ref, active_from, active_to, status FROM policies WHERE id = :id";
        cmd.Parameters.Add("id", OracleDbType.Int64).Value = id;
        await using var r = await cmd.ExecuteReaderAsync(ct);
        return await r.ReadAsync(ct) ? new Policy(r.GetInt64(0), r.GetString(1), r.GetString(2), r.GetDateTime(3), r.GetDateTime(4), r.GetString(5)) : null;
    }

    public async Task<Claim?> FindClaimAsync(long id, CancellationToken ct)
    {
        await using var conn = new OracleConnection(connectionString);
        await conn.OpenAsync(ct);
        await using var cmd = conn.CreateCommand();
        cmd.BindByName = true;
        cmd.CommandText = "SELECT id, policy_id, incident_date, reported_at, amount, status, description FROM claims WHERE id = :id";
        cmd.Parameters.Add("id", OracleDbType.Int64).Value = id;
        await using var r = await cmd.ExecuteReaderAsync(ct);
        return await r.ReadAsync(ct) ? ReadClaim(r) : null;
    }

    public async Task<IReadOnlyList<Claim>> ListClaimsAsync(CancellationToken ct)
    {
        await using var conn = new OracleConnection(connectionString);
        await conn.OpenAsync(ct);
        await using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT id, policy_id, incident_date, reported_at, amount, status, description FROM claims ORDER BY id";
        await using var r = await cmd.ExecuteReaderAsync(ct);
        var claims = new List<Claim>();
        while (await r.ReadAsync(ct)) claims.Add(ReadClaim(r));
        return claims;
    }

    private static Claim ReadClaim(DbDataReader r) => new(r.GetInt64(0), r.GetInt64(1), r.GetDateTime(2), r.GetDateTime(3), r.GetDecimal(4), r.GetString(5), r.GetString(6));
}

public static class LabConnection
{
    public static string FromEnvironment(bool admin = false)
    {
        string Required(string name) => Environment.GetEnvironmentVariable(name)
            ?? throw new InvalidOperationException($"Missing environment variable {name}");
        return new OracleConnectionStringBuilder
        {
            DataSource = $"{Required("LAB_DB_HOST")}:{Required("LAB_DB_PORT")}/{Required("LAB_DB_SERVICE")}",
            UserID = admin ? "SYSTEM" : Required("LAB_DB_USER"),
            Password = Required(admin ? "ORACLE_PWD" : "LAB_APP_PASSWORD"),
            ConnectionTimeout = 5
        }.ConnectionString;
    }
}
