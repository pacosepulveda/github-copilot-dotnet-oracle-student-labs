using Insurance.Infrastructure;
using Oracle.ManagedDataAccess.Client;
using System.Text.RegularExpressions;

if (args.Length == 0) { Console.Error.WriteLine("Usage: init | check | sql <file>"); return 2; }
try
{
    if (args[0] == "init")
    {
        // Only for this isolated lab. The API never uses SYSTEM.
        await using var admin = new OracleConnection(LabConnection.FromEnvironment(admin: true));
        for (var attempt = 1; ; attempt++)
        {
            try { await admin.OpenAsync(); break; }
            catch (OracleException) when (attempt < 90)
            { Console.WriteLine($"Waiting for Oracle ({attempt}/90)..."); await Task.Delay(5000); }
        }
        var user = Environment.GetEnvironmentVariable("LAB_DB_USER") ?? "";
        var password = Environment.GetEnvironmentVariable("LAB_APP_PASSWORD") ?? "";
        if (user != "CLAIMS_APP" || !Regex.IsMatch(password, "^[a-zA-Z0-9]{12,64}$")) throw new InvalidOperationException("Invalid lab user/password format.");
        await using var cmd = admin.CreateCommand();
        // Check whether the application tablespace already exists.
        cmd.CommandText = """
            SELECT COUNT(*)
            FROM dba_tablespaces
            WHERE tablespace_name = 'CLAIMS_DATA'
            """;

        var tablespaceExists =
            Convert.ToInt32(await cmd.ExecuteScalarAsync()) > 0;

        if (!tablespaceExists)
        {
            Console.WriteLine("Creating CLAIMS_DATA tablespace...");

            // Determine the Oracle data directory dynamically (image-portable).
            cmd.CommandText = """
                SELECT file_name
                FROM dba_data_files
                WHERE tablespace_name = 'SYSTEM'
                ORDER BY file_id
                FETCH FIRST 1 ROW ONLY
                """;
            var systemDataFile = Convert.ToString(await cmd.ExecuteScalarAsync());
            var dataDirectory = Path.GetDirectoryName(systemDataFile);
            if (string.IsNullOrWhiteSpace(dataDirectory))
                throw new InvalidOperationException("Cannot determine Oracle data directory.");

            cmd.CommandText = $"""
                CREATE TABLESPACE CLAIMS_DATA
                DATAFILE '{dataDirectory.Replace("'", "''")}/claims_data01.dbf'
                SIZE 20M
                AUTOEXTEND ON NEXT 10M
                MAXSIZE 200M
                """;

            await cmd.ExecuteNonQueryAsync();

            Console.WriteLine("CLAIMS_DATA tablespace created.");
        }
        else
        {
            Console.WriteLine("CLAIMS_DATA tablespace already exists.");
        }

        // Create the application user with a limited quota.
        cmd.CommandText =
            $"CREATE USER {user} IDENTIFIED BY \"{password}\" " +
            "DEFAULT TABLESPACE CLAIMS_DATA " +
            "TEMPORARY TABLESPACE TEMP " +
            "QUOTA 100M ON CLAIMS_DATA";
        try { await cmd.ExecuteNonQueryAsync(); }
        catch (OracleException ex) when (ex.Number == 1920) { /* existing lab user */ }
        cmd.CommandText = $"GRANT CREATE SESSION, CREATE TABLE, CREATE PROCEDURE, CREATE SEQUENCE TO {user}";
        await cmd.ExecuteNonQueryAsync();
        await admin.CloseAsync();
        await using var conn = new OracleConnection(LabConnection.FromEnvironment());
        await conn.OpenAsync();
        await RunFile(conn, "database/schema/001-schema.sql", ignoreExisting: true);
        await RunFile(conn, "database/seed/001-seed.sql");
        await RunFile(conn, "database/packages/pkg_claims.sql");
        await Check(conn);
        Console.WriteLine("Database initialized.");
        return 0;
    }
    await using var db = new OracleConnection(LabConnection.FromEnvironment());
    await db.OpenAsync();
    if (args[0] == "check") { await Check(db); return 0; }
    if (args[0] == "sql" && args.Length == 2) { await RunFile(db, args[1]); return 0; }
    Console.Error.WriteLine("Unknown command."); return 2;
}
catch (OracleException ex) { Console.Error.WriteLine($"Oracle error ORA-{ex.Number:D5}. Check database readiness, schema or SQL; do not print credentials."); return 1; }
catch (Exception ex) { Console.Error.WriteLine($"{ex.GetType().Name}: {ex.Message}"); return 1; }

static async Task RunFile(OracleConnection conn, string file, bool ignoreExisting = false)
{
    var text = await File.ReadAllTextAsync(file);
    foreach (var statement in Regex.Split(text, @"(?m)^-- @statement\s*$").Select(s => s.Trim()).Where(s => s.Length > 0))
    {
        await using var cmd = conn.CreateCommand();
        cmd.CommandText = statement;
        try
        {
            if (Regex.IsMatch(statement, @"^\s*(SELECT|WITH)\b", RegexOptions.IgnoreCase))
            {
                await using var r = await cmd.ExecuteReaderAsync();
                Console.WriteLine(string.Join(" | ", Enumerable.Range(0, r.FieldCount).Select(r.GetName)));
                while (await r.ReadAsync())
                    Console.WriteLine(string.Join(" | ", Enumerable.Range(0, r.FieldCount).Select(i => r.IsDBNull(i) ? "NULL" : Convert.ToString(r.GetValue(i), System.Globalization.CultureInfo.InvariantCulture))));
            }
            else await cmd.ExecuteNonQueryAsync();
        }
        catch (OracleException ex) when (ignoreExisting && ex.Number == 955) { /* existing table */ }
    }
}
static async Task Check(OracleConnection conn)
{
    await using var cmd = conn.CreateCommand();
    cmd.CommandText = "SELECT COUNT(*) FROM user_objects WHERE object_name = 'PKG_CLAIMS' AND object_type IN ('PACKAGE','PACKAGE BODY') AND status = 'VALID'";
    if (Convert.ToInt32(await cmd.ExecuteScalarAsync()) != 2) throw new InvalidOperationException("PKG_CLAIMS not valid; inspect USER_ERRORS.");
    cmd.CommandText = "SELECT pkg_claims.total_amount(101) FROM dual";
    var total = Convert.ToDecimal(await cmd.ExecuteScalarAsync());
    if (total != 1500m) throw new InvalidOperationException($"Unexpected seed total: {total}");
    Console.WriteLine("Oracle OK: PKG_CLAIMS valid; policy 101 total = 1500.");
}
