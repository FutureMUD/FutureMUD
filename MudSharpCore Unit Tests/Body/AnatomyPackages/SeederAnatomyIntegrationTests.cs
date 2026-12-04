#nullable enable

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using DatabaseSeeder;
using Microsoft.EntityFrameworkCore;

using Microsoft.VisualStudio.TestTools.UnitTesting;
using MudSharp.Body;
using MudSharp.Body.AnatomyPackages;
using MudSharp.Database;
using MudSharp.Models;
using MySqlConnector;

namespace MudSharp_Unit_Tests.AnatomyPackages;

[TestClass]
public class SeederAnatomyIntegrationTests
{
	[TestMethod]
	[TestCategory("Integration")]
	[DataRow(false, false)]
	[DataRow(true, false)]
	[DataRow(false, true)]
	public void Execute_RollsBackOccupiedCapabilityChangeAndRecordsOneNormalizedProposal(bool explicitMultiSaveTransaction, bool leaveLastSaveToExecutor)
	{
		var configuration = RequireOptInConfiguration();
		using var db = SeederConsole.CreateContext(configuration.ConnectionString);
		var part = db.BodypartProtos.SingleOrDefault(x => x.Id == configuration.PartId)
			?? throw new AssertInconclusiveException($"Configured anatomy part #{configuration.PartId} does not exist.");
		var originalType = part.BodypartType;
		Assert.IsTrue(IsOccupied(db, part), $"Configured part #{part.Id} is not occupied by a body or race.");
		var targetType = OppositeCapability(originalType);
		var seeder = new CapabilityChangingSeeder(part.Id, targetType, explicitMultiSaveTransaction, leaveLastSaveToExecutor);
		var packageName = $"{seeder.Name} anatomy update";
		var overlappingDraft = new AnatomyChangePackage
		{
			Name = packageName,
			OwnerAccountId = 8001,
			Status = "Draft",
			Policy = "block",
			Edits = "[]",
			Baselines = "{}",
			UpdatedUtc = DateTime.UtcNow
		};
		db.AnatomyChangePackages.Add(overlappingDraft);
		db.SaveChanges();
		AnatomyPackageService.Stage(db, overlappingDraft, 8001, part.BodyId, part.Id, "part-type", "Grabbing");
		var draftId = overlappingDraft.Id;
		var draftEdits = overlappingDraft.Edits;
		var draftBaseline = overlappingDraft.Baselines;
		var expectedBefore = originalType.ToString(System.Globalization.CultureInfo.InvariantCulture);
		var expectedAfter = targetType.ToString(System.Globalization.CultureInfo.InvariantCulture);

		try
		{
			for (var attempt = 0; attempt < 2; attempt++)
			{
				var result = SeederExecutionService.Execute(db, seeder, Array.Empty<SeederQuestion>(),
					new Dictionary<string, string>(), new Version(1, 0));
				Assert.IsFalse(result.Success);
				Assert.IsTrue(result.Exception?.Message.Contains("rolled back") == true, result.Exception?.ToString());
				Assert.AreEqual(originalType, db.BodypartProtos.AsNoTracking().Single(x => x.Id == part.Id).BodypartType,
					"The published definition must remain unchanged after each attempted installer run.");
				var package = db.AnatomyChangePackages.AsNoTracking().Single(x => x.Name == packageName && x.Status == "Proposed");
				var edit = JsonSerializer.Deserialize<AnatomyEdit[]>(package.Edits)!.Single();
				Assert.AreEqual(part.BodyId, edit.PrototypeId);
				Assert.AreEqual(part.Id, edit.PartId);
				Assert.AreEqual("part-type", edit.Field);
				Assert.AreEqual(expectedBefore, edit.Before);
				Assert.AreEqual(expectedAfter, edit.After);
				Assert.AreEqual(1, db.AnatomyChangePackages.AsNoTracking().Count(x => x.Name == packageName && x.Status == "Proposed"),
					"An exact rerun should reuse the proposal instead of duplicating it.");
				var preservedDraft = db.AnatomyChangePackages.AsNoTracking().Single(x => x.Id == draftId);
				Assert.AreEqual("Draft", preservedDraft.Status);
				Assert.AreEqual(draftEdits, preservedDraft.Edits);
				Assert.AreEqual(draftBaseline, preservedDraft.Baselines);
			}
			var proposal = db.AnatomyChangePackages.Single(x => x.Name == packageName && x.Status == "Proposed");
			AnatomyPackageService.Transition(db, proposal, 8002, true, "adopt", "");
			Assert.IsFalse(AnatomyPackageService.Visible(proposal, 8001, true));
			AnatomyPackageService.Transition(db, proposal, 8002, true, "submit", "");
			AnatomyPackageService.Transition(db, proposal, 8002, true, "approve", "");
			AnatomyPackageService.Transition(db, proposal, 8002, true, "queue", "");
			AnatomyPackageService.ApplyQueued(db, proposal.Id);
			Assert.AreEqual("Applied", proposal.Status, proposal.Report);
			Assert.AreEqual(targetType, db.BodypartProtos.AsNoTracking().Single(x => x.Id == part.Id).BodypartType);
			var staleDraft = db.AnatomyChangePackages.Single(x => x.Id == draftId);
			Assert.IsTrue(AnatomyPackageService.Validate(db, staleDraft).Any(message => message.Contains("rebase")));
			Assert.ThrowsExactly<InvalidOperationException>(() => AnatomyPackageService.Rebase(db, staleDraft, 8001));
			var retry = SeederExecutionService.Execute(db, seeder, [], new Dictionary<string, string>(), new Version(1, 0));
			Assert.IsTrue(retry.Success, retry.Exception?.ToString());
		}
		finally
		{
			db.ChangeTracker.Clear();
			db.BodypartProtos.Single(x => x.Id == part.Id).BodypartType = originalType;
			db.AnatomyChangePackages.RemoveRange(db.AnatomyChangePackages.Where(x => x.Name == packageName));
			db.SaveChanges();
		}
	}

	[TestMethod]
	[TestCategory("Integration")]
	public void Startup_BlocksQueuedRevisionAfterSeederChangesPublishedWording()
	{
		var configuration = RequireOptInConfiguration();
		using var db = SeederConsole.CreateContext(configuration.ConnectionString);
		var part = db.BodypartProtos.Single(x => x.Id == configuration.PartId);
		Assert.IsTrue(IsOccupied(db, part));
		var originalFlag = part.UseLimbSeverDescription;
		var originalType = part.BodypartType;
		var package = new AnatomyChangePackage { Name = $"Anatomy baseline {Guid.NewGuid():N}", OwnerAccountId = 8003,
			Edits = "[]", Baselines = "{}", UpdatedUtc = DateTime.UtcNow };
		db.AnatomyChangePackages.Add(package);
		db.SaveChanges();
		try
		{
			AnatomyPackageService.Stage(db, package, 8003, part.BodyId, part.Id, "part-type", OppositeCapability(originalType).ToString());
			foreach (var action in new[] { "submit", "approve", "queue" })
				AnatomyPackageService.Transition(db, package, 8003, true, action, "");
			var seeder = new Moq.Mock<IDatabaseSeeder>();
			seeder.Setup(x => x.Name).Returns(package.Name);
			seeder.Setup(x => x.SeedData(db, Moq.It.IsAny<IReadOnlyDictionary<string, string>>()))
				.Returns(() =>
				{
					part.UseLimbSeverDescription = !originalFlag;
					db.SaveChanges();
					return "Updated the severance wording.";
				});
			var result = SeederExecutionService.Execute(db, seeder.Object, [], new Dictionary<string, string>(), new Version(1, 0));
			Assert.IsTrue(result.Success, result.Exception?.ToString());
			db.ChangeTracker.Clear();
			AnatomyPackageService.ApplyQueued(db, package.Id);
			var blocked = db.AnatomyChangePackages.Single(x => x.Id == package.Id);
			Assert.AreEqual("Blocked", blocked.Status, blocked.Report);
			StringAssert.Contains(blocked.Report, "rebase");
			var currentPart = db.BodypartProtos.AsNoTracking().Single(x => x.Id == part.Id);
			Assert.AreEqual(!originalFlag, currentPart.UseLimbSeverDescription);
			Assert.AreEqual(originalType, currentPart.BodypartType);
		}
		finally
		{
			db.ChangeTracker.Clear();
			db.BodypartProtos.Single(x => x.Id == part.Id).UseLimbSeverDescription = originalFlag;
			db.AnatomyChangePackages.Remove(db.AnatomyChangePackages.Single(x => x.Id == package.Id));
			db.SaveChanges();
		}
	}

	[TestMethod]
	[TestCategory("Integration")]
	public void Execute_RejectsUnrepresentableProtectedWeightLimitChange()
	{
		var configuration = RequireOptInConfiguration();
		using var db = SeederConsole.CreateContext(configuration.ConnectionString);
		var part = db.BodypartProtos.SingleOrDefault(x => x.Id == configuration.PartId)
			?? throw new AssertInconclusiveException($"Configured anatomy part #{configuration.PartId} does not exist.");
		Assert.IsTrue(IsOccupied(db, part), $"Configured part #{part.Id} is not occupied by a body or race.");
		var original = part.WeightLimit;
		var result = SeederExecutionService.Execute(db, new WeightLimitChangingSeeder(part.Id), Array.Empty<SeederQuestion>(),
			new Dictionary<string, string>(), new Version(1, 0));

		Assert.IsFalse(result.Success);
		StringAssert.Contains(result.Exception?.Message ?? string.Empty, "WeightLimit");
		Assert.AreEqual(original, db.BodypartProtos.AsNoTracking().Single(x => x.Id == part.Id).WeightLimit);
		Assert.AreEqual(0, db.AnatomyChangePackages.Count(x => x.Name == "Unsupported anatomy WeightLimit test anatomy update"));
	}

	[TestMethod]
	[TestCategory("Integration")]
	public void RolledBackShapeIdCannotEscapeIntoAReviewPackage()
	{
		var configuration = RequireOptInConfiguration();
		using var db = SeederConsole.CreateContext(configuration.ConnectionString);
		var part = db.BodypartProtos.Single(x => x.Id == configuration.PartId);
		var originalShape = part.BodypartShapeId;
		var name = $"Anatomy rollback {Guid.NewGuid():N}";
		var seeder = new Moq.Mock<IDatabaseSeeder>();
		seeder.Setup(x => x.Name).Returns(name);
		seeder.Setup(x => x.SeedData(db, Moq.It.IsAny<IReadOnlyDictionary<string, string>>())).Returns(() =>
		{
			using var tx = db.Database.BeginTransaction();
			var shape = new BodypartShape { Name = name };
			db.BodypartShapes.Add(shape);
			db.SaveChanges();
			part.BodypartShapeId = shape.Id;
			db.SaveChanges();
			tx.Commit();
			return name;
		});
		var result = SeederExecutionService.Execute(db, seeder.Object, [], new Dictionary<string, string>(), new Version(1, 0));
		Assert.IsFalse(result.Success);
		StringAssert.Contains(result.Exception!.Message, "needs a definition created by that transaction");
		Assert.IsFalse(db.BodypartShapes.Any(x => x.Name == name));
		Assert.IsFalse(db.AnatomyChangePackages.Any(x => x.Name == name + " anatomy update"));
		Assert.AreEqual(originalShape, db.BodypartProtos.AsNoTracking().Single(x => x.Id == part.Id).BodypartShapeId);
	}

	private static (string ConnectionString, long PartId) RequireOptInConfiguration()
	{
		var connectionString = Environment.GetEnvironmentVariable("FUTUREMUD_ANATOMY_TEST_CONNECTION");
		var partText = Environment.GetEnvironmentVariable("FUTUREMUD_ANATOMY_TEST_PART");
		if (string.IsNullOrWhiteSpace(connectionString) || !long.TryParse(partText, out var partId) || partId <= 0)
			throw new AssertInconclusiveException("Set FUTUREMUD_ANATOMY_TEST_CONNECTION and FUTUREMUD_ANATOMY_TEST_PART to opt in.");
		var builder = new MySqlConnectionStringBuilder(connectionString);
		if (builder.Server is not ("localhost" or "127.0.0.1" or "::1") ||
		    !(builder.Database.StartsWith("bodyqa_", StringComparison.OrdinalIgnoreCase) || builder.Database.StartsWith("codex_anatomy_", StringComparison.OrdinalIgnoreCase)))
			throw new AssertFailedException("Anatomy integration tests only write to bodyqa_ or codex_anatomy_ databases on loopback.");
		return (connectionString, partId);
	}

	private static bool IsOccupied(FuturemudDatabaseContext db, BodypartProto part) =>
		db.BodyProtos.Any(x => x.Id == part.BodyId && (x.Races.Any() || db.Bodies.Any(b => b.BodyPrototypeId == x.Id))) ||
		db.RacesAdditionalBodyparts.Any(x => x.BodypartId == part.Id);

	private static int OppositeCapability(int current) => current switch
	{
		(int)BodypartTypeEnum.GrabbingWielding => (int)BodypartTypeEnum.Wear,
		(int)BodypartTypeEnum.Wear => (int)BodypartTypeEnum.GrabbingWielding,
		_ => throw new AssertInconclusiveException("The configured part must be Wear or GrabbingWielding.")
	};

	private sealed class CapabilityChangingSeeder(long partId, int targetType, bool explicitTransaction, bool leaveLastSaveToExecutor) : IDatabaseSeeder
	{
		public IEnumerable<(string Id, string Question, Func<FuturemudDatabaseContext, IReadOnlyDictionary<string, string>, bool> Filter,
			Func<string, FuturemudDatabaseContext, (bool Success, string error)> Validator)> SeederQuestions => Array.Empty<(string, string,
			Func<FuturemudDatabaseContext, IReadOnlyDictionary<string, string>, bool>, Func<string, FuturemudDatabaseContext, (bool, string)>)>();
		public int SortOrder => 0;
		public string Name { get; } = $"Occupied anatomy regression {Guid.NewGuid():N}";
		public string Tagline => "test";
		public string FullDescription => "test";
		public string SeedData(FuturemudDatabaseContext context, IReadOnlyDictionary<string, string> questionAnswers)
		{
			using var transaction = explicitTransaction ? context.Database.BeginTransaction() : null;
			var part = context.BodypartProtos.Single(x => x.Id == partId);
			if (explicitTransaction)
			{
				part.BodypartType = targetType == (int)BodypartTypeEnum.Wear ? (int)BodypartTypeEnum.Grabbing : (int)BodypartTypeEnum.Wielding;
				context.SaveChanges();
			}
			part.BodypartType = targetType;
			if (!leaveLastSaveToExecutor) context.SaveChanges();
			transaction?.Commit();
			return "Completed capability update.";
		}
		public ShouldSeedResult ShouldSeedData(FuturemudDatabaseContext context) => ShouldSeedResult.ReadyToInstall;
	}

	private sealed class WeightLimitChangingSeeder(long partId) : IDatabaseSeeder
	{
		public IEnumerable<(string Id, string Question, Func<FuturemudDatabaseContext, IReadOnlyDictionary<string, string>, bool> Filter,
			Func<string, FuturemudDatabaseContext, (bool Success, string error)> Validator)> SeederQuestions => Array.Empty<(string, string,
			Func<FuturemudDatabaseContext, IReadOnlyDictionary<string, string>, bool>, Func<string, FuturemudDatabaseContext, (bool, string)>)>();
		public int SortOrder => 0;
		public string Name => "Unsupported anatomy WeightLimit test";
		public string Tagline => "test";
		public string FullDescription => "test";
		public string SeedData(FuturemudDatabaseContext context, IReadOnlyDictionary<string, string> questionAnswers)
		{
			var part = context.BodypartProtos.Single(x => x.Id == partId);
			part.WeightLimit += 1.0;
			context.SaveChanges();
			return "Completed capability update.";
		}
		public ShouldSeedResult ShouldSeedData(FuturemudDatabaseContext context) => ShouldSeedResult.ReadyToInstall;
	}
}
