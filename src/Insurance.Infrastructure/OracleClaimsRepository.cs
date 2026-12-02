using Insurance.Application;
using Oracle.ManagedDataAccess.Client;
using System.Data;
using System.Data.Common;

namespace Insurance.Infrastructure;

public sealed class OracleClaimsRepository(string connectionString) : IClaimsRepository, IClaimStatusRepository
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

    public async Task<IReadOnlyList<Claim>> ListClaimsAsync(string? status, long? policyId, CancellationToken ct)
    {
        await using var conn = new OracleConnection(connectionString);
        await conn.OpenAsync(ct);

        await using var cmd = conn.CreateCommand();
        cmd.BindByName = true;

        var sql = """
            SELECT id, policy_id, incident_date, reported_at, amount, status, description
            FROM claims
            WHERE 1 = 1
            """;

        if (status is not null)
        {
            sql += """

                  AND status = :status
                """;
            cmd.Parameters.Add("status", OracleDbType.Varchar2).Value = status;
        }

        if (policyId.HasValue)
        {
            sql += """

                  AND policy_id = :policy_id
                """;
            cmd.Parameters.Add("policy_id", OracleDbType.Int64).Value = policyId.Value;
        }

        sql += """

            ORDER BY id
            """;

        cmd.CommandText = sql;

        await using var r = await cmd.ExecuteReaderAsync(ct);
        var claims = new List<Claim>();
        while (await r.ReadAsync(ct))
        {
            claims.Add(ReadClaim(r));
        }

        return claims;
    }

    public async Task<Claim> CreateClaimAsync(long policyId, DateTime incidentDate, decimal amount, string description, CancellationToken ct)
    {
        await using var conn = new OracleConnection(connectionString);
        await conn.OpenAsync(ct);
        using var tx = conn.BeginTransaction();
        long id;
        await using (var next = conn.CreateCommand())
        {
            next.Transaction = tx;
            next.CommandText = "SELECT claims_seq.NEXTVAL FROM dual";
            await using var reader = await next.ExecuteReaderAsync(ct);
            if (!await reader.ReadAsync(ct)) throw new InvalidOperationException("Claim sequence unavailable.");
            id = reader.GetInt64(0);
        }
        var now = DateTime.UtcNow;
        var reportedAt = new DateTime(now.Ticks - now.Ticks % TimeSpan.TicksPerSecond, DateTimeKind.Utc);
        await using var cmd = conn.CreateCommand();
        cmd.Transaction = tx;
        cmd.BindByName = true;
        cmd.CommandText = """
            INSERT INTO claims (id, policy_id, incident_date, reported_at, amount, status, description)
            VALUES (:id, :policy_id, :incident_date, :reported_at, :amount, 'OPEN', :description)
            """;
        cmd.Parameters.Add("id", OracleDbType.Int64).Value = id;
        cmd.Parameters.Add("policy_id", OracleDbType.Int64).Value = policyId;
        cmd.Parameters.Add("incident_date", OracleDbType.Date).Value = incidentDate.Date;
        cmd.Parameters.Add("reported_at", OracleDbType.Date).Value = reportedAt;
        cmd.Parameters.Add("amount", OracleDbType.Decimal).Value = amount;
        cmd.Parameters.Add("description", OracleDbType.Varchar2).Value = description;
        await cmd.ExecuteNonQueryAsync(ct);
        await tx.CommitAsync(ct);
        return new Claim(id, policyId, incidentDate.Date, reportedAt, amount, "OPEN", description);
    }

    public async Task<ClaimStatusWriteOutcome> TransitionStatusAsync(
        long claimId,
        string customerRef,
        string expectedStatus,
        string targetStatus,
        string? reason,
        CancellationToken ct)
    {
        await using var conn = new OracleConnection(connectionString);
        await conn.OpenAsync(ct);
        using var tx = conn.BeginTransaction();

        try
        {
            await using var cmd = conn.CreateCommand();
            cmd.Transaction = tx;
            cmd.BindByName = true;
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandText = "pkg_claims.transition_status";
            cmd.Parameters.Add("p_claim_id", OracleDbType.Int64).Value = claimId;
            cmd.Parameters.Add("p_customer_ref", OracleDbType.Varchar2).Value = customerRef;
            cmd.Parameters.Add("p_expected_status", OracleDbType.Varchar2).Value = expectedStatus;
            cmd.Parameters.Add("p_new_status", OracleDbType.Varchar2).Value = targetStatus;
            cmd.Parameters.Add("p_reason", OracleDbType.Varchar2).Value = (object?)reason ?? DBNull.Value;
            var outcomeParameter = cmd.Parameters.Add("p_outcome", OracleDbType.Varchar2, 32);
            outcomeParameter.Direction = ParameterDirection.Output;

            await cmd.ExecuteNonQueryAsync(ct);

            var outcome = Convert.ToString(outcomeParameter.Value);
            if (outcome == "UPDATED")
            {
                await tx.CommitAsync(ct);
                return ClaimStatusWriteOutcome.Updated;
            }

            var writeOutcome = outcome switch
            {
                "NOT_FOUND_OR_NOT_OWNED" => ClaimStatusWriteOutcome.NotFoundOrNotOwned,
                "STATUS_CONFLICT" => ClaimStatusWriteOutcome.StatusConflict,
                _ => throw new InvalidOperationException("Unknown Oracle claim status outcome.")
            };

            await tx.RollbackAsync(ct);
            return writeOutcome;
        }
        catch (Exception operationException)
        {
            try
            {
                await tx.RollbackAsync(CancellationToken.None);
            }
            catch (Exception rollbackException)
            {
                throw new AggregateException(operationException, rollbackException);
            }

            throw;
        }
    }

    public async Task<ClaimsSummary?> GetClaimsSummaryAsync(long policyId, CancellationToken ct)
    {
        await using var conn = new OracleConnection(connectionString);
        await conn.OpenAsync(ct);

        // Query 1: Verify policy existence
        object? policyExists;
        await using (var checkCmd = conn.CreateCommand())
        {
            checkCmd.BindByName = true;
            checkCmd.CommandText = "SELECT 1 FROM policies WHERE id = :policy_id";
            checkCmd.Parameters.Add("policy_id", OracleDbType.Int64).Value = policyId;
            policyExists = await checkCmd.ExecuteScalarAsync(ct);
        }

        if (policyExists == null)
        {
            return null;
        }

        // Query 2: Aggregate claims by status
        await using var aggCmd = conn.CreateCommand();
        aggCmd.BindByName = true;
        aggCmd.CommandText = """
            SELECT status, COUNT(*) as count_per_status, SUM(amount) as total_per_status
            FROM claims
            WHERE policy_id = :policy_id
            GROUP BY status
            ORDER BY status
            """;
        aggCmd.Parameters.Add("policy_id", OracleDbType.Int64).Value = policyId;

        await using var aggReader = await aggCmd.ExecuteReaderAsync(ct);

        var byStatus = new Dictionary<string, int>();
        int totalClaimCount = 0;
        decimal totalAmount = 0m;

        while (await aggReader.ReadAsync(ct))
        {
            string status = aggReader.GetString(0);
            int countPerStatus = Convert.ToInt32(aggReader.GetInt64(1));
            decimal amountPerStatus = aggReader.GetDecimal(2);

            byStatus[status] = countPerStatus;
            totalClaimCount += countPerStatus;
            totalAmount += amountPerStatus;
        }

        return new ClaimsSummary(policyId, totalClaimCount, totalAmount, byStatus);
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
