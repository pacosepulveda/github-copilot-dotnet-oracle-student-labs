using Insurance.Application;
using Oracle.ManagedDataAccess.Client;

namespace Insurance.Infrastructure;

public sealed class P06ClaimsQuery(string connectionString)
{
    public async Task<IReadOnlyList<(
        long Id,
        long PolicyId,
        DateTime IncidentDate,
        decimal Amount,
        string Status)>> ListAsync(
        long policyId, string? status, string? search, CancellationToken ct)
    {
        await using var conn = new OracleConnection(connectionString);
        await conn.OpenAsync(ct);
        await using var cmd = conn.CreateCommand();
        cmd.BindByName = true;

        var sql = """
            SELECT id, policy_id, incident_date, amount, status
            FROM claims
            WHERE policy_id = :policy_id
            """;

        cmd.Parameters.Add("policy_id", OracleDbType.Int64).Value = policyId;

        if (status is not null)
        {
            sql += " AND status = :status";
            cmd.Parameters.Add("status", OracleDbType.Varchar2).Value = status;
        }

        if (!string.IsNullOrEmpty(search))
        {
            sql += " AND INSTR(description, :search) > 0";
            cmd.Parameters.Add("search", OracleDbType.Varchar2).Value = search;
        }

        cmd.CommandText = sql + " ORDER BY id";

        var claims = new List<(
            long Id,
            long PolicyId,
            DateTime IncidentDate,
            decimal Amount,
            string Status)>();

        await using var reader = await cmd.ExecuteReaderAsync(ct);
        while (await reader.ReadAsync(ct))
        {
            claims.Add((
                reader.GetInt64(0),
                reader.GetInt64(1),
                reader.GetDateTime(2),
                reader.GetDecimal(3),
                reader.GetString(4)));
        }

        return claims;
    }
}
