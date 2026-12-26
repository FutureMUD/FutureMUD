#nullable enable

using FutureMUD.Web.Publishing;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.Text.Json;

namespace FutureMUD.Web.Tests;

[TestClass]
public class ReleasePackagingManifestTests
{
	[TestMethod]
	public async Task StableProducts_UseFrameworkDependentSingleFilePackaging()
	{
		var path = Path.Combine(AppContext.BaseDirectory, "Configuration", "release-products.json");
		await using var stream = File.OpenRead(path);
		var manifest = await JsonSerializer.DeserializeAsync<ReleaseProductManifest>(
			stream,
			new JsonSerializerOptions(JsonSerializerDefaults.Web));

		Assert.IsNotNull(manifest);
		var root = LocateRepositoryRoot().FullName;
		Assert.IsNotEmpty(manifest.Products);
		foreach (var product in manifest.Products.Where(product => product.Id is not ("mudclient" or "terrainplanner")))
		{
			Assert.AreEqual("single-file", product.PackageKind, product.Id);
			Assert.IsTrue(product.FrameworkDependent, product.Id);
			Assert.IsTrue(product.SingleFile, product.Id);
			Assert.IsTrue(product.IncludeNativeLibrariesForSelfExtract, product.Id);
		}

		var mudClient = manifest.Products.Single(product => product.Id == "mudclient");
		Assert.AreEqual("mudclient", mudClient.PackageKind);
		Assert.IsFalse(mudClient.FrameworkDependent);
		Assert.IsTrue(mudClient.SingleFile);
		Assert.IsTrue(mudClient.IncludeNativeLibrariesForSelfExtract);
		Assert.IsTrue(File.Exists(Path.Combine(root, mudClient.WebProjectPath!)));
		Assert.IsTrue(File.Exists(Path.Combine(root, mudClient.PackageScriptPath!)));

		var terrainPlanner = manifest.Products.Single(product => product.Id == "terrainplanner");
		Assert.AreEqual("terrainplanner", terrainPlanner.PackageKind);
		Assert.IsFalse(terrainPlanner.FrameworkDependent);
		Assert.IsNotEmpty(terrainPlanner.Runtimes);
		Assert.IsTrue(File.Exists(Path.Combine(root, terrainPlanner.PackageScriptPath!)));
		Assert.IsTrue(manifest.Products.Single(product => product.Id == "terrainapi").Retired);

		var itemSeeder = manifest.Products.Single(product => product.Id == "itemseeder");
		Assert.AreEqual("itemseeder-v", itemSeeder.TagPrefix);
		Assert.IsTrue(File.Exists(Path.Combine(root, itemSeeder.ProjectPath!)));
		Assert.AreEqual("itemseeder-{version}-{runtime}.zip", itemSeeder.ArchiveName);
		CollectionAssert.AreEqual(new[] { "win-x64", "linux-x64", "linux-arm64" }, itemSeeder.Runtimes.ToArray());
	}

	[TestMethod]
	public void PublishWorkflow_AllowsRetiredTerrainApiManifestEntryWithoutPublishingIt()
	{
		var repositoryRoot = LocateRepositoryRoot();
		var workflow = File.ReadAllText(Path.Combine(repositoryRoot.FullName, ".github", "workflows", "publish-products.yml"));

		StringAssert.Contains(workflow, "-not (Test-Path -LiteralPath 'ItemSeeder/ItemSeeder.csproj' -PathType Leaf)");
		StringAssert.Contains(workflow, "terrainapi = [pscustomobject]@{");
		StringAssert.Contains(workflow, "Retired = $true");
		var publishingTagRegex = workflow
			.Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries)
			.Single(line => line.Contains(@"\A(?<product>", StringComparison.Ordinal));
		Assert.IsFalse(publishingTagRegex.Contains("terrainapi", StringComparison.Ordinal));
		StringAssert.Contains(publishingTagRegex, "itemseeder");

		var historicalBackfill = File.ReadAllText(Path.Combine(repositoryRoot.FullName, ".github", "workflows", "backfill-products.yml"));
		var backfillTagRegex = historicalBackfill
			.Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries)
			.Single(line => line.Contains("$env:RELEASE_TAG -cnotmatch", StringComparison.Ordinal));
		Assert.IsFalse(backfillTagRegex.Contains("itemseeder", StringComparison.Ordinal));
	}

	[TestMethod]
	public async Task ReleaseWorkflows_ValidateCurrentAndPreSplitProductInventories()
	{
		var repositoryRoot = LocateRepositoryRoot();
		var manifestPath = Path.Combine(repositoryRoot.FullName, "FutureMUD.Web", "Configuration", "release-products.json");
		await using var stream = File.OpenRead(manifestPath);
		var manifest = await JsonSerializer.DeserializeAsync<ReleaseProductManifest>(
			stream,
			new JsonSerializerOptions(JsonSerializerDefaults.Web));
		Assert.IsNotNull(manifest);

		var currentIds = manifest.Products.Select(product => product.Id).ToArray();
		static string[] ReadIds(string workflow, string variable)
		{
			var line = workflow.Split('\n').Single(x => x.Contains($"${variable} = [string[]]", StringComparison.Ordinal));
			return line.Split('\'').Where((_, index) => index % 2 == 1).ToArray();
		}

		var publishWorkflow = File.ReadAllText(Path.Combine(repositoryRoot.FullName, ".github", "workflows", "publish-products.yml"));
		StringAssert.Contains(publishWorkflow, "$definitions.Count -eq $legacyAllowedIds.Count");
		StringAssert.Contains(publishWorkflow, "[void]$allowedDefinitions.Remove('itemseeder')");

		var backfillWorkflow = File.ReadAllText(Path.Combine(repositoryRoot.FullName, ".github", "workflows", "backfill-products.yml"));
		CollectionAssert.AreEquivalent(currentIds, ReadIds(publishWorkflow, "allowedIds"));
		CollectionAssert.AreEquivalent(currentIds, ReadIds(backfillWorkflow, "allowedIds"));
		CollectionAssert.AreEquivalent(currentIds.Where(id => id != "itemseeder").ToArray(),
			ReadIds(publishWorkflow, "legacyAllowedIds"));
	}

	private static DirectoryInfo LocateRepositoryRoot()
	{
		var directory = new DirectoryInfo(AppContext.BaseDirectory);
		while (directory is not null && !Directory.Exists(Path.Combine(directory.FullName, ".github")))
		{
			directory = directory.Parent;
		}

		return directory ?? throw new DirectoryNotFoundException("Could not locate the FutureMUD repository root.");
	}
}
