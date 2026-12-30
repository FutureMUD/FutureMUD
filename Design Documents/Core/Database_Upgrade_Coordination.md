# Database Upgrade Coordination

EF design-time tooling uses `FUTUREMUD_EF_CONNECTION_STRING` when explicitly supplied. Otherwise its factory selects a credential-free `futuremud_design_time` placeholder with a fixed provider version, so model inspection and migration generation require no database connection or setup. Database-changing EF commands require a real configured connection; the factory no longer silently uses a shared development password. The engine and interactive installer retain their own connection configuration workflows.

## Scope

`MudsharpDatabaseLibrary` coordinates startup migrations, pre-upgrade backups, failed-upgrade recovery, rollback state, blank snapshot import/export, and backup retention. The coordinator is designed so a process failure leaves enough state for the next startup to make a safe decision.

## Settings

The MySql.Data client boundary accepts the legacy `SslMode=None` connection option and translates it to `Disabled`, which preserves its existing no-TLS meaning after Connector/NET removed the old spelling. Parsing is option-aware so quoted passwords and other values are preserved. Other TLS modes and the driver's default remain unchanged, and saved connection configuration is not rewritten.

`DatabaseBackupSettings.json` controls the backup directory, retained SQL backup count, automatic pre-migration backups, and automatic rollback recovery. Missing settings create the defaults. Invalid retained-count or directory values are repaired in memory. Malformed JSON is replaced on disk with usable defaults so one damaged configuration file does not permanently prevent startup.

## Upgrade lifecycle

`PrepareForStartup` validates the connection string, working directory, and executable type before doing work. It then:

1. loads and repairs backup settings;
2. examines any existing `db-upgrade-state.json`;
3. restores an earlier backup only when automatic recovery is enabled, the recorded database matches, and the recorded backup exists;
4. queries pending migrations;
5. creates and prunes a backup when enabled; and
6. writes pending migrations and target state before returning.

`ApplyPreparedMigrations` persists `MigrationAttempted = true` before invoking the migration service. A thrown migration therefore leaves an actionable state file. Explicit rollback records the error before restoring; a successful restore archives the state as `rolled-back`, while a restore failure leaves the failure state for the next startup. Successful completion removes the active state file.

The EF migration service applies the complete pending set in one migrate-to-latest operation, with progress reported from EF's migration-applying events. It does not target each pending migration ID in sequence, so a missing historical row cannot make later applied migrations appear to be rollback work.

Disabled backups remain supported. Pending migration state is still written, but no backup path is claimed and automatic restore is not attempted without one.

For MySQL regex timeout 3699 during the CellSpatialExpansion preflight CALL, a migration-context command interceptor attempts one bounded, two-second diagnostic SELECT on the original failed connection before EF disposes it. It reads the prepared scan query and bound pattern from existing session variables and validates their expected shape. It attaches only schema identifiers, query/pattern, connection ID and migration context to the original exception; no definition values or credentials are collected. Explicit rollback includes this context in the existing state's `LastError` before restoring the backup. A closed/unavailable connection or secondary diagnostic failure records capture unavailable and preserves the original exception and rollback behavior. It never opens another connection or changes regex/global logging settings. Ordinary failures retain their original error text. Provider connection usability after an actual timeout remains a native verification requirement; this diagnostic does not fix regex performance.

## Exact decimal values in native backups

Manual backups (`impdebug backup`), pre-migration backups and blank snapshot generation use the same MySQL exporter. A MySQL `DECIMAL` can hold more digits than a .NET `decimal`. In particular, a `DECIMAL(58,29)` can lose its last fractional digit before the backup writer receives the value.

For tables containing decimals, the exporter asks MySQL to return each decimal as text under its original column name. The dump contains quoted decimal strings and preserves SQL `NULL`. On import MySQL assigns the strings directly to the original decimal columns. This leaves the table definitions and the restore path unchanged. Earlier dumps cannot recover digits that were already lost.

The provider treats custom queries as a list of tables to include. The exporter therefore supplies a query for every base table, retaining `SELECT *` for tables without decimals. It checks the provider's table list before moving the temporary dump into place. If the table list changed during export, retry the backup after schema changes have finished.

### Native decimal regression

The normal unit suite needs no server. For a real round trip, set `FUTUREMUD_BACKUP_TEST_CONNECTION` privately to a MySQL server on `127.0.0.1` with no database selected. The account must be able to create and drop a disposable schema. Run these commands from the repository root.

```text
dotnet build tests/MySqlDecimalBackupRoundTrip -m:1
dotnet run --project tests/MySqlDecimalBackupRoundTrip --no-build
```

The check creates a randomly named schema, inserts `0.12345678901234567890123456785` as a SQL literal, takes a native backup, changes the data and restores the backup. It compares `CAST(amount AS CHAR)` on the server and checks a null value and an unrelated table. Reading a .NET decimal in this check could mask the lost digit. The check removes its temporary files and schema when it finishes.

## Snapshot and retention behavior

Blank database snapshot import and export use unique temporary directories. The directories are removed in `finally` blocks after both success and exceptions. Export replaces the concrete database name with the maintained placeholder; import performs the reverse substitution before restore, doubling embedded backticks to keep the name inside its MySQL identifier. Empty names and control characters are rejected before import, including line breaks that could interfere with script delimiter directives. Restore explicitly creates and selects the target database before invoking the backup importer. Maintained snapshots may contain EF-generated idempotent migration deltas appended after the backup dump. Import restores the base dump first, then executes the appended delta section against the target database with support for MySQL `DELIMITER` directives before verifying the latest migration-history row.

Backup pruning considers SQL files only, orders them newest first, and deletes entries beyond `RetainedBackupCount`.

## Verification contract

The normal database-library suite covers request validation, missing and damaged settings, migration progress, attempted-state ordering, matching and mismatched recovery, missing backups, disabled backups, successful and failed rollback, completion, snapshot cleanup on exceptions, and backup pruning. EF mapping checks remain limited to named compatibility requirements rather than model-wide snapshots.
