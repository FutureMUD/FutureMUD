#nullable enable

using Microsoft.VisualStudio.TestTools.UnitTesting;
using MudSharp.Documentation.Export;
using MudSharp.GameItems;
using System;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;

namespace MudSharp_Unit_Tests.Documentation;

[TestClass]
public sealed class DocumentationCatalogueExporterTests
{
	[TestMethod]
	public void CatalogueContainsAllCodeBackedMetadataFamiliesAndGroupsOverloads()
	{
		var generatedAt = new DateTimeOffset(2026, 7, 15, 0, 0, 0, TimeSpan.Zero);
		var catalogue = DocumentationCatalogueExporter.CreateCatalogue(null, new string('a', 40), generatedAt);

		Assert.IsNotEmpty(catalogue.Commands);
		Assert.IsNotEmpty(catalogue.ProgFunctions);
		Assert.IsNotEmpty(catalogue.ProgTypes);
		Assert.IsNotEmpty(catalogue.CollectionExtensions);
		Assert.IsNotEmpty(catalogue.ItemComponents);
		Assert.AreEqual(catalogue.ProgFunctions.Count, catalogue.ProgFunctions.Select(function => function.Name).Distinct(StringComparer.OrdinalIgnoreCase).Count());
		Assert.IsTrue(catalogue.Commands.Any(command => command.Audience == "admin"));
		Assert.IsTrue(catalogue.Commands.Any(command => command.ConditionalHelp.Count > 0));
		Assert.IsTrue(catalogue.ProgFunctions
			.SelectMany(function => function.Overloads)
			.All(overload => !string.IsNullOrWhiteSpace(overload.GeneralHelp)));
		Assert.IsTrue(catalogue.ProgFunctions
			.SelectMany(function => function.Overloads)
			.SelectMany(overload => overload.Parameters)
			.All(parameter => !string.IsNullOrWhiteSpace(parameter.Help)));
		Assert.IsTrue(catalogue.ProgFunctions
			.SelectMany(function => function.Overloads)
			.Any(overload => overload.Parameters.Count > 0 && overload.Help != overload.GeneralHelp));
	}

	[TestMethod]
	public void CatalogueGenerationIsDeterministicForFixedInputs()
	{
		var generatedAt = new DateTimeOffset(2026, 7, 15, 0, 0, 0, TimeSpan.Zero);
		var first = DocumentationCatalogueExporter.CreateCatalogue(null, new string('b', 40), generatedAt);
		var second = DocumentationCatalogueExporter.CreateCatalogue(null, new string('b', 40), generatedAt);

		Assert.AreEqual(JsonSerializer.Serialize(first), JsonSerializer.Serialize(second));
	}

	[TestMethod]
	public async Task FileExportRequiresACompleteCommitSha()
	{
		var path = Path.Combine(Path.GetTempPath(), $"futuremud-documentation-{Guid.NewGuid():N}.json");
		await Assert.ThrowsExactlyAsync<ArgumentException>(() =>
			DocumentationCatalogueExporter.ExportAsync(path, "development"));
		Assert.IsFalse(File.Exists(path));
	}

	[TestMethod]
	public void PrerequisiteAudit_AccountsForExportedComponentsAndExplainsDependencies()
	{
		var repository = new DirectoryInfo(AppContext.BaseDirectory);
		while (repository is not null && !Directory.Exists(Path.Combine(repository.FullName, "Design Documents", "Data"))) repository = repository.Parent;
		Assert.IsNotNull(repository);
		var temporary = Directory.CreateTempSubdirectory("FutureMUD-wearable-owner-audit-");
		try
		{
			var data = Directory.CreateDirectory(Path.Combine(temporary.FullName, "Design Documents", "Data"));
			var seeding = Directory.CreateDirectory(Path.Combine(temporary.FullName, "Design Documents", "Seeding"));
			foreach (var file in new[] { "Seeded_Item_Components.json", "Seeded_Materials.json", "Seeded_Liquids.json", "Seeded_Gases.json", "SeededTagHierarchy.csv" })
				File.Copy(Path.Combine(repository.FullName, "Design Documents", "Data", file), Path.Combine(data.FullName, file));
			var result = IndustrialisedPrerequisiteAuditExporter.Run(temporary.FullName, false);
			Assert.AreEqual(0, result.Errors.Count, string.Join(Environment.NewLine, result.Errors));
			var rows = File.ReadLines(Path.Combine(seeding.FullName, "Industrialised_Component_Prerequisite_Audit.tsv"))
				.Skip(1).Where(line => !string.IsNullOrWhiteSpace(line)).Select(line => line.Split('\t')).ToArray();
			Assert.IsNotEmpty(rows);
			using var types = JsonDocument.Parse(File.ReadAllText(Path.Combine(data.FullName, "Item_Component_Types.json")));
			var exported = types.RootElement.EnumerateArray().ToArray();
			var registry = new GameItemComponentManager().RegistrationAuditEntries
				.ToDictionary(x => x.CanonicalDatabaseType);
			CollectionAssert.AreEquivalent(registry.Keys.ToArray(), rows.Select(row => row[0]).ToArray());
			CollectionAssert.AreEquivalent(registry.Keys.ToArray(),
				exported.Select(x => x.GetProperty("Component Type Name").GetString()).ToArray());
			foreach (var component in exported)
			{
				var name = component.GetProperty("Component Type Name").GetString()!;
				Assert.AreEqual(registry[name].PreventsManualLoad,
					component.GetProperty("Prevents Manual Load").GetBoolean(), name);
			}
			var report = rows.Single(row => row[0] == "MarketReport");
			Assert.AreEqual("MarketKnowledgeSeeder", report[9]);
			Assert.AreEqual("dependency-bound", report[11]);
			foreach (var type in new[] { "Grave", "Ossuary" })
			{
				var fixture = rows.Single(row => row[0] == type);
				Assert.AreEqual("Runtime", fixture[9]);
				Assert.AreEqual("system-or-context-owned", fixture[11]);
			}
			foreach (var row in rows)
			{
				Assert.IsFalse(string.IsNullOrWhiteSpace(row[11]), row[0]);
				if (row[11] == "dependency-bound")
				{
					Assert.IsFalse(string.IsNullOrWhiteSpace(row[12]), row[0]);
				}
			}
			Assert.IsTrue(exported.Any(x => x.GetProperty("Prevents Manual Load").GetBoolean()));
			Assert.IsTrue(exported.Any(x => !x.GetProperty("Prevents Manual Load").GetBoolean()));
			Assert.AreEqual(0, IndustrialisedPrerequisiteAuditExporter.Run(temporary.FullName, true).Errors.Count);
		}
		finally { temporary.Delete(true); }
	}
}
