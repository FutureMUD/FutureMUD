#nullable enable
using DatabaseSeeder;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using MudSharp.Database;
using System;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;

namespace MudSharp_Unit_Tests;

[TestClass]
public class BlankDatabaseSnapshotTests
{
	[TestMethod]
	public void EmbeddedBlankSnapshot_PreservesCommittedBytesAndMigrationAssessment()
	{
		var directory = GetDatabaseSeederProjectDirectory();
		using var embedded = BlankDatabaseSnapshotManifest.OpenEmbeddedSnapshot();
		using var committed = File.OpenRead(BlankDatabaseSnapshotManifest.GetSnapshotPath(directory));
		Assert.AreEqual(Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(committed)),
			Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(embedded)));
		var manifest = BlankDatabaseSnapshotManifest.LoadEmbedded();
		Assert.IsNotNull(manifest);
		Assert.AreEqual(BlankDatabaseSnapshotManifest.Load(directory)!.LatestMigrationId, manifest.LatestMigrationId);
		var assessment = BlankDatabaseSnapshotManager.AssessEmbedded(manifest.LatestMigrationId);
		Assert.IsTrue(assessment.CanUseSnapshot);
		Assert.IsTrue(assessment.UsesEmbeddedSnapshot);
		Assert.IsFalse(BlankDatabaseSnapshotManager.AssessEmbedded("a newer migration").CanUseSnapshot);
		Assert.IsFalse(BlankDatabaseSnapshotManager.AssessEmbedded(null).CanUseSnapshot);
	}

	[TestMethod]
	public void CommittedBlankSnapshot_AllowsOrdinaryArchivesAndDurableMaintenanceClaims()
	{
		var snapshot = File.ReadAllText(BlankDatabaseSnapshotManifest.GetSnapshotPath(GetDatabaseSeederProjectDirectory()));
		var archive = ReadTableDeclaration(snapshot, "characterarchives");
		// Multiple ordinary archives need a null lifecycle. Each spell still has a single archive.
		StringAssert.Matches(archive, new Regex(@"`LifecycleId` char\(36\)[^,\r\n]* DEFAULT NULL"));
		StringAssert.Contains(archive, "UNIQUE KEY `IX_CharacterArchives_LifecycleId` (`LifecycleId`)");
		StringAssert.Contains(archive, "FOREIGN KEY (`CharacterId`) REFERENCES `characters` (`Id`) ON DELETE RESTRICT");

		var maintenance = ReadTableDeclaration(snapshot, "servermaintenancetasks");
		StringAssert.Contains(maintenance, "PRIMARY KEY (`TaskKey`)");
		StringAssert.Contains(maintenance, "`Revision` bigint NOT NULL");
		StringAssert.Contains(maintenance, "`IntervalMinutes` int DEFAULT NULL");
		StringAssert.Contains(maintenance, "`RecentRuns` mediumtext");
		StringAssert.Contains(ReadTableDeclaration(snapshot, "discordremoteinvocations"), "`DetailsExpired` tinyint(1) NOT NULL DEFAULT '0'");
	}

	[TestMethod]
	public void CommittedBlankSnapshot_PreservesIntrinsicRacialMeritAssociations()
	{
		var snapshot = File.ReadAllText(BlankDatabaseSnapshotManifest.GetSnapshotPath(GetDatabaseSeederProjectDirectory()));
		var table = ReadTableDeclaration(snapshot, "races_merits");
		StringAssert.Contains(table, "PRIMARY KEY (`RaceId`,`MeritId`)");
		StringAssert.Contains(table, "FOREIGN KEY (`RaceId`) REFERENCES `races` (`Id`) ON DELETE CASCADE");
		StringAssert.Contains(table, "FOREIGN KEY (`MeritId`) REFERENCES `merits` (`Id`) ON DELETE CASCADE");
		StringAssert.Contains(snapshot, $"('{MigrationId<MudSharp.Migrations.IntrinsicRacialMerits>()}',");
	}

	[TestMethod]
	public void CommittedBlankSnapshot_HasDirectRoomOwnershipAndImmutableSpatialProvenance()
	{
		var snapshot = File.ReadAllText(BlankDatabaseSnapshotManifest.GetSnapshotPath(GetDatabaseSeederProjectDirectory()));
		var room = ReadTableDeclaration(snapshot, "rooms");
		Assert.IsFalse(room.Contains("`RoomId`", StringComparison.Ordinal));
		StringAssert.Contains(room, "`ZoneId` bigint NOT NULL");
		foreach (var coordinate in new[] { "X", "Y", "Z" }) StringAssert.Contains(room, $"`{coordinate}` int NOT NULL");
		Assert.IsFalse(snapshot.Contains("CREATE TABLE `cells`", StringComparison.Ordinal));
		Assert.IsFalse(snapshot.Contains("CREATE TABLE `areas_cells`", StringComparison.Ordinal));
		StringAssert.Contains(ReadTableDeclaration(snapshot, "areas_rooms"), "PRIMARY KEY (`AreaId`,`RoomId`)");
		foreach (var table in new[] { "roomspatialmigrationledger", "roomspatialareamigrationledger", "roomspatialcontractionledger", "roomspatialareacontractionledger" })
			Assert.IsFalse(ReadTableDeclaration(snapshot, table).Contains("FOREIGN KEY", StringComparison.Ordinal), "Historical identities must survive later deletion: " + table);
	}

	[TestMethod]
	public void CommittedBlankSnapshot_CelestialsSupportDenseSources()
	{
		var snapshot = File.ReadAllText(BlankDatabaseSnapshotManifest.GetSnapshotPath(GetDatabaseSeederProjectDirectory()));
		var table = ReadTableDeclaration(snapshot, "celestials");
		StringAssert.Contains(table, "`Definition` longtext");
		StringAssert.Contains(table, "PRIMARY KEY (`Id`)");
	}

	[TestMethod]
	public void CommittedBlankSnapshot_PreservesMergedHaggleAndArmageddonSchema()
	{
		var snapshot = File.ReadAllText(BlankDatabaseSnapshotManifest.GetSnapshotPath(GetDatabaseSeederProjectDirectory()));
		StringAssert.Contains(ReadTableDeclaration(snapshot, "shops"), "`HagglingConfiguration` mediumtext");
		StringAssert.Contains(ReadTableDeclaration(snapshot, "tracks"), "FOREIGN KEY (`CharacterInstanceId`) REFERENCES `characterinstances` (`Id`) ON DELETE SET NULL");
		var lifecycle = ReadTableDeclaration(snapshot, "magicspelllifecycles");
		StringAssert.Contains(lifecycle, "`RoomHazardLastPulseUtc` datetime(6)");
		StringAssert.Contains(lifecycle, "`RoomHazardNextPulseUtc` datetime(6)");
		StringAssert.Contains(snapshot, $"('{MigrationId<MudSharp.Migrations.PersistRoomHazardPulseCursor>()}',");
		StringAssert.Contains(snapshot, $"('{MigrationId<MudSharp.Migrations.AddShopHaggling>()}',");
	}

	private static string MigrationId<T>() =>
		((Microsoft.EntityFrameworkCore.Migrations.MigrationAttribute)Attribute.GetCustomAttribute(
			typeof(T), typeof(Microsoft.EntityFrameworkCore.Migrations.MigrationAttribute))!).Id;

	private const string LatestMigrationId = "20260829082253_AddOutfitTemplateItemSkin";

	[TestMethod]
	public void CommittedBlankSnapshot_HasUnboundRegionalLifeAndSharedParticipantIndex()
	{
		var snapshot = File.ReadAllText(BlankDatabaseSnapshotManifest.GetSnapshotPath(GetDatabaseSeederProjectDirectory()));
		var pool = ReadTableDeclaration(snapshot, "regionalgatheringpools");
		StringAssert.Contains(pool, "PRIMARY KEY (`OwnerKind`,`OwnerId`)");
		StringAssert.Contains(pool, "REFERENCES `regionalgatheringprofiles` (`Id`) ON DELETE RESTRICT");
		Assert.IsFalse(pool.Contains("REFERENCES `areas`", StringComparison.Ordinal));
		Assert.IsFalse(pool.Contains("REFERENCES `zones`", StringComparison.Ordinal));
		foreach (var field in new[] { "Revision", "Stock", "Capacity", "Initialised", "Inherit" }) StringAssert.Contains(pool, $"`{field}`");
		StringAssert.Contains(ReadTableDeclaration(snapshot, "regionalgatheringprofiles"), "`Definition` longtext");
		StringAssert.Contains(ReadTableDeclaration(snapshot, "magicgatheringparticipants"), "KEY `IX_MagicGatheringParticipants_SharedSource` (`SourceKey`)");
		StringAssert.Contains(snapshot, $"('{MigrationId<MudSharp.Migrations.RegionalLandGathering>()}',");
	}

    [TestMethod]
    public void CommittedBlankSnapshotManifest_TracksLatestMigration()
    {
        string assetDirectory = GetDatabaseSeederProjectDirectory();
        BlankDatabaseSnapshotManifest? manifest = BlankDatabaseSnapshotManifest.Load(assetDirectory);

        Assert.IsNotNull(manifest);
        Assert.IsTrue(File.Exists(BlankDatabaseSnapshotManifest.GetSnapshotPath(assetDirectory)));

        string latestMigrationId = GetLatestMigrationIdFromSource();
        Assert.AreEqual(latestMigrationId, manifest!.LatestMigrationId);
    }

	[TestMethod]
	public void CommittedBlankSnapshot_StoresOptionalDiscordDigestState()
	{
		var snapshot = File.ReadAllText(BlankDatabaseSnapshotManifest.GetSnapshotPath(GetDatabaseSeederProjectDirectory()));
		StringAssert.Contains(ReadTableDeclaration(snapshot, "discordaccountlinks"), "`EconomyRiskDigestState` mediumtext");
	}

	[TestMethod]
	public void CommittedBlankSnapshot_StoresConfirmedManualSentenceOverrides()
	{
		var snapshot = File.ReadAllText(BlankDatabaseSnapshotManifest.GetSnapshotPath(GetDatabaseSeederProjectDirectory()));
		StringAssert.Matches(ReadTableDeclaration(snapshot, "crimes"), new Regex(@"`ManualSentenceMinimumOverride` int(?:\(11\))? NOT NULL DEFAULT (?:0|'0')(?=,|\s)"));
	}

	[TestMethod]
	public void CommittedBlankSnapshot_RecordsLatestMigrationInHistory()
	{
		string assetDirectory = GetDatabaseSeederProjectDirectory();
		string snapshot = File.ReadAllText(BlankDatabaseSnapshotManifest.GetSnapshotPath(assetDirectory));
		string latestMigrationId = GetLatestMigrationIdFromSource();
		Assert.IsFalse(snapshot.Contains('\uFEFF'), "An embedded byte-order mark makes appended SQL invalid for MySQL import.");
		Assert.IsFalse(snapshot.Contains("\u00EF\u00BB\u00BF"), "An incorrectly decoded byte-order mark also makes appended SQL invalid.");

		// The maintained MySQL dump writes migration history in a batched INSERT, so the
		// newest migration is usually not the first tuple after VALUES.
		Assert.IsTrue(snapshot.Contains($"('{latestMigrationId}',", StringComparison.Ordinal),
			$"The blank database snapshot does not record migration {latestMigrationId}.");
	}

	[TestMethod]
	public void CommittedBlankSnapshot_AppendedDeltasUseDumpTableCasing()
	{
		var snapshotPath = BlankDatabaseSnapshotManifest.GetSnapshotPath(GetDatabaseSeederProjectDirectory());
		var snapshot = File.ReadAllText(snapshotPath);
		var marker = snapshot.IndexOf("-- EF-generated idempotent delta", StringComparison.Ordinal);
		// A full refresh already contains every migration in the database dump and therefore has no
		// appended delta section. Older maintained snapshots may still append an idempotent delta;
		// validate that section when present, otherwise validate the complete refreshed dump.
		var deltas = marker >= 0 ? snapshot[marker..] : snapshot;
		foreach (var table in new[]
		         {
			         "__EFMigrationsHistory", "Vehicles", "VehicleProtos", "VehicleOccupantSlotProtos",
			         "VehicleMovementProfileProtos", "VehiclePropulsionProfileProtos",
			         "CharacterCombatSettings", "TraitDefinitions", "RangedCovers", "LootTables",
			         "EditableItems", "OutfitTemplateItems", "MagicSpells", "CharacterMagicCapabilityStates", "VancianMagicOperations",
			         "RoomEnvironmentalStates", "EnvironmentalMagicOperations", "MagicGatheringOperations"
		         })
		{
			Assert.IsFalse(deltas.Contains($"`{table}`", StringComparison.Ordinal),
				$"Snapshot SQL must use the lowercase table names created by the maintained dump, not `{table}`.");
		}
	}

	[TestMethod]
	public void CommittedBlankSnapshot_ContainsEnvironmentalStateAndDurableOperationKeys()
	{
		var snapshotPath = BlankDatabaseSnapshotManifest.GetSnapshotPath(GetDatabaseSeederProjectDirectory());
		var snapshot = File.ReadAllText(snapshotPath);
		var stateTable = ReadTableDeclaration(snapshot, "roomenvironmentalstates");
		StringAssert.Contains(stateTable, "PRIMARY KEY (`RoomId`)");
		StringAssert.Contains(stateTable, "REFERENCES `rooms` (`Id`) ON DELETE CASCADE");
		foreach (var column in new[]
		         {
			         "SchemaVersion", "Revision", "ScarDamage", "LastDefileUtc", "RecentPressure",
			         "PressureReferenceUtc", "PressureHalfLifeSeconds", "PressureProfileId", "PressureDecayAnchor"
		         })
		{
			StringAssert.Contains(stateTable, $"`{column}`");
		}

		var operationTable = ReadTableDeclaration(snapshot, "environmentalmagicoperations");
		StringAssert.Contains(operationTable, "PRIMARY KEY (`Id`)");
		StringAssert.Contains(operationTable, "`AppliedPressure`");
		Assert.IsFalse(operationTable.Contains("FOREIGN KEY", StringComparison.Ordinal),
			"Explicit operation identities must survive deletion of their cells, actors and profiles.");
		StringAssert.Contains(snapshot, "`EnvironmentalMagicBindingMode`");
		StringAssert.Contains(snapshot, "`EnvironmentalMagicProfileId`");
	}

	[TestMethod]
	public void CommittedBlankSnapshot_ContainsGatheringReceiptSchema()
	{
		var snapshotPath = BlankDatabaseSnapshotManifest.GetSnapshotPath(GetDatabaseSeederProjectDirectory());
		var snapshot = File.ReadAllText(snapshotPath);
		var operationTable = ReadTableDeclaration(snapshot, "magicgatheringoperations");
		StringAssert.Contains(operationTable, "PRIMARY KEY (`Id`)");
		StringAssert.Contains(operationTable, "`MethodKey`");
		StringAssert.Contains(operationTable, "`MethodVersion`");
		StringAssert.Contains(operationTable, "`SourceDebited`");
		StringAssert.Contains(operationTable, "`BodilyCostApplied`");
		StringAssert.Contains(operationTable, "`DestinationCredited`");
		StringAssert.Contains(operationTable, "`AccountingPersisted`");
		StringAssert.Contains(operationTable, "`NotificationCompleted`");
		StringAssert.Contains(operationTable, "`Status`");
		Assert.IsFalse(operationTable.Contains("FOREIGN KEY", StringComparison.Ordinal),
			"Gathering receipts must remain available after an actor, cell or configuration is deleted.");
	}

	private static string ReadTableDeclaration(string snapshot, string tableName)
	{
		var declaration = Regex.Match(snapshot,
			$@"CREATE TABLE(?: IF NOT EXISTS)? `{Regex.Escape(tableName)}`\s*\(.*?;",
			RegexOptions.Singleline | RegexOptions.CultureInvariant);
		Assert.IsTrue(declaration.Success, $"Snapshot does not create `{tableName}`.");
		return declaration.Value;
	}

    [TestMethod]
    public void Assess_WhenManifestIsCurrent_BlankDatabaseUsesSnapshotImport()
    {
        using TemporaryDirectoryHarness harness = new();
        WriteSnapshotFiles(harness.DirectoryPath, LatestMigrationId);

        BlankDatabaseSnapshotAssessment assessment = BlankDatabaseSnapshotManager.Assess(
            harness.DirectoryPath,
            LatestMigrationId);
        DatabaseBootstrapMode mode = BlankDatabaseSnapshotManager.SelectBootstrapMode(databaseLooksBlank: true, assessment);

        Assert.IsTrue(assessment.CanUseSnapshot);
        Assert.AreEqual(DatabaseBootstrapMode.SnapshotImport, mode);
    }

    [TestMethod]
    public void Assess_WhenManifestIsStale_BlankDatabaseFallsBackToFreshMigrations()
    {
        using TemporaryDirectoryHarness harness = new();
        WriteSnapshotFiles(harness.DirectoryPath, "20260401010101_PreviousMigration");

        BlankDatabaseSnapshotAssessment assessment = BlankDatabaseSnapshotManager.Assess(
            harness.DirectoryPath,
            LatestMigrationId);
        DatabaseBootstrapMode mode = BlankDatabaseSnapshotManager.SelectBootstrapMode(databaseLooksBlank: true, assessment);

        Assert.IsFalse(assessment.CanUseSnapshot);
        StringAssert.Contains(assessment.Reason, "stale");
        Assert.AreEqual(DatabaseBootstrapMode.FreshMigration, mode);
    }

	[TestMethod]
	public void Refresh_WhenConnectionStringIsSupplied_UsesThatDatabase()
	{
		using TemporaryDirectoryHarness harness = new();
		const string connectionString =
			"server=localhost;port=3307;database=demo_dbo;uid=tester;password=secret;";
		FakeDatabaseUpgradeCoordinator coordinator = new();

		BlankDatabaseSnapshotManifest manifest = BlankDatabaseSnapshotManifest.Refresh(
			harness.DirectoryPath,
			coordinator,
			new Version(3, 0, 0),
			connectionString);

		Assert.AreEqual(connectionString, coordinator.LatestMigrationConnectionString);
		Assert.AreEqual(connectionString, coordinator.SnapshotRequest?.ConnectionString);
		Assert.AreEqual("3.0.0", manifest.ProductVersion);
	}

    private static string GetDatabaseSeederProjectDirectory()
    {
        return Path.GetFullPath(Path.Combine(
            AppContext.BaseDirectory,
            "..",
            "..",
            "..",
            "..",
            "DatabaseSeeder", "Assets", "Database"));
    }

    private static string GetLatestMigrationIdFromSource()
    {
        string migrationsDirectory = Path.GetFullPath(Path.Combine(
            AppContext.BaseDirectory,
            "..",
            "..",
            "..",
            "..",
            "MudsharpDatabaseLibrary",
            "Migrations"));
        return Directory
            .GetFiles(migrationsDirectory, "*.cs")
            .Select(Path.GetFileNameWithoutExtension)
            .Where(x => !string.IsNullOrWhiteSpace(x))
            .Where(x => x != "FutureMUDContextModelSnapshot")
            .Where(x => !x!.EndsWith(".Designer", StringComparison.Ordinal))
            .OrderBy(x => x, StringComparer.Ordinal)
            .Last()!;
    }

    private static void WriteSnapshotFiles(string directoryPath, string latestMigrationId)
    {
        File.WriteAllText(
            BlankDatabaseSnapshotManifest.GetSnapshotPath(directoryPath),
            "CREATE TABLE `__EFMigrationsHistory` (`MigrationId` varchar(150) NOT NULL);");
        File.WriteAllText(
            BlankDatabaseSnapshotManifest.GetManifestPath(directoryPath),
            $@"{{
  ""ProductVersion"": ""2.3.0.0"",
  ""LatestMigrationId"": ""{latestMigrationId}"",
  ""GeneratedUtc"": ""2026-04-03T00:00:00Z""
}}");
    }

    private sealed class TemporaryDirectoryHarness : IDisposable
    {
        public TemporaryDirectoryHarness()
        {
            DirectoryPath = Path.Combine(Path.GetTempPath(), "FutureMUD-Codex", Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(DirectoryPath);
        }

        public string DirectoryPath { get; }

        public void Dispose()
        {
            if (Directory.Exists(DirectoryPath))
            {
                Directory.Delete(DirectoryPath, recursive: true);
            }
        }
    }

	private sealed class FakeDatabaseUpgradeCoordinator : IDatabaseUpgradeCoordinator
	{
		public string? LatestMigrationConnectionString { get; private set; }
		public DatabaseUpgradeRequest? SnapshotRequest { get; private set; }

		public string? GetLatestMigrationId(string connectionString)
		{
			LatestMigrationConnectionString = connectionString;
			return LatestMigrationId;
		}

		public void CreateBlankDatabaseSnapshot(DatabaseUpgradeRequest request, string snapshotPath,
			string databaseNamePlaceholder)
		{
			SnapshotRequest = request;
			File.WriteAllText(snapshotPath, databaseNamePlaceholder);
		}

		public DatabaseUpgradePreparation PrepareForStartup(DatabaseUpgradeRequest request) =>
			throw new NotSupportedException();

		public void ApplyPreparedMigrations(DatabaseUpgradePreparation preparation,
			Action<DatabaseMigrationProgress>? progressAction = null) => throw new NotSupportedException();

		public void RollbackPreparedUpgrade(DatabaseUpgradePreparation preparation, Exception? exception = null) =>
			throw new NotSupportedException();

		public void CompletePreparedUpgrade(DatabaseUpgradePreparation preparation) => throw new NotSupportedException();
		public bool DatabaseLooksBlank(string connectionString) => throw new NotSupportedException();

		public void ImportBlankDatabaseSnapshot(string connectionString, string scriptPath,
			string databaseNamePlaceholder) => throw new NotSupportedException();

		public void ImportBlankDatabaseSnapshot(string connectionString, Stream script, string databaseNamePlaceholder) => throw new NotSupportedException();

		public void RecreateEmptyDatabase(string connectionString) => throw new NotSupportedException();
		public string CreateBackup(DatabaseUpgradeRequest request) => throw new NotSupportedException();
	}
}
