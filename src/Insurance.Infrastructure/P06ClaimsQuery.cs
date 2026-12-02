using Insurance.Application;
using Oracle.ManagedDataAccess.Client;

namespace Insurance.Infrastructure;

// Deliberately flawed query for the isolated P06 lab only.
public sealed class P06ClaimsQuery(string connectionString)
{
    public async Task<IReadOnlyList<Claim>> ListAsync(
        long policyId, string? status, string? search, CancellationToken ct)
    {
        await using var conn = new OracleConnection(connectionString);
        await conn.OpenAsync(ct);
        await using var cmd = conn.CreateCommand();
        cmd.BindByName = true;

        var sql = "SELECT id, policy_id, incident_date, reported_at, amount, status, description FROM claims WHERE policy_id = :policy_id";
        cmd.Parameters.Add("policy_id", OracleDbType.Int64).Value = policyId;
        if (status is not null)
        {
            sql += " AND status = :status";
            cmd.Parameters.Add("status", OracleDbType.Varchar2).Value = status;
        }
        if (!string.IsNullOrEmpty(search))
        {
            sql += $" AND INSTR(description, '{search}') > 0";
        }

        cmd.CommandText = sql + " ORDER BY id";
        var claims = new List<Claim>();
        await using var reader = await cmd.ExecuteReaderAsync(ct);
        while (await reader.ReadAsync(ct))
            claims.Add(new Claim(reader.GetInt64(0), reader.GetInt64(1),
                reader.GetDateTime(2), reader.GetDateTime(3), reader.GetDecimal(4),
                reader.GetString(5), reader.GetString(6)));
        return claims;
    }
}
