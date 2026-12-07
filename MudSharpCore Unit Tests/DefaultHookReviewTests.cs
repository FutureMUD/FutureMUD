#nullable enable
using System;
using System.Linq;
using System.Reflection;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Accounts;
using MudSharp.Character;
using MudSharp.Commands.Modules;
using MudSharp.Effects.Concrete;
using MudSharp.Effects;
using MudSharp.Events.Hooks;
using MudSharp.Framework;
using MudSharp.Framework.Save;
using MudSharp.FutureProg;
using MudSharp.PerceptionEngine;
using DbCharacter = MudSharp.Models.Character;

namespace MudSharp_Unit_Tests;

[TestClass]
public class DefaultHookReviewTests
{
	[TestMethod]
	public void Reconcile_UnionOfRules_InstallsOnceAndRemovesOnlyAfterLastMatch()
	{
		var hook = Mock.Of<IHook>();
		var pc = new Mock<ICharacter>();
		var hasHook = false;
		pc.Setup(x => x.InstallHook(hook)).Returns(() =>
		{
			if (hasHook) return false;
			hasHook = true;
			return true;
		});
		pc.Setup(x => x.RemoveHook(hook)).Returns(() =>
		{
			if (!hasHook) return false;
			hasHook = false;
			return true;
		});
		var yes = Filter(pc.Object, true, true);
		var no = Filter(pc.Object, false, true);
		Assert.AreEqual(ProgModule.HookReviewResult.Added, ProgModule.ReconcileCharacterHook(pc.Object, hook, [no, yes]));
		Assert.AreEqual(ProgModule.HookReviewResult.Unchanged, ProgModule.ReconcileCharacterHook(pc.Object, hook, [yes]));
		Assert.AreEqual(ProgModule.HookReviewResult.Removed, ProgModule.ReconcileCharacterHook(pc.Object, hook, [no]));
		Assert.AreEqual(ProgModule.HookReviewResult.Unchanged, ProgModule.ReconcileCharacterHook(pc.Object, hook, [no]));
		pc.VerifySet(x => x.HooksChanged = true, Times.Exactly(2));
	}

	[TestMethod]
	public void Reconcile_FilterFailsOrReturnsNull_PreservesAttachment()
	{
		var pc = new Mock<ICharacter>();
		var hook = Mock.Of<IHook>();
		foreach (var filter in new[] { Filter(pc.Object, false, false), Filter(pc.Object, null, true) })
		{
			Assert.AreEqual(ProgModule.HookReviewResult.FilterFailed, ProgModule.ReconcileCharacterHook(pc.Object, hook, [Filter(pc.Object, false, true), filter]));
		}
		pc.Verify(x => x.RemoveHook(hook), Times.Never);
		pc.Verify(x => x.InstallHook(hook), Times.Never);
		pc.VerifySet(x => x.HooksChanged = true, Times.Never);
	}

	private static IFutureProg Filter(ICharacter character, object? result, bool success)
	{
		var prog = new Mock<IFutureProg>();
		prog.Setup(x => x.ExecuteWithStatus(out result!, character)).Returns(success);
		return prog.Object;
	}

	[TestMethod]
	public void Population_ClassifiesPersistentIdentitiesAndIncludesOfflineAndDeceased()
	{
		var pc = new DbCharacter { Id = 1, BodyId = 11, Status = (int)CharacterStatus.Deceased };
		var npc = new DbCharacter { Id = 2, BodyId = 12 };
		npc.NpcsCharacter.Add(new MudSharp.Models.Npc());
		var guest = new DbCharacter { Id = 3, BodyId = 13, Guest = new MudSharp.Models.Guest() };
		var archived = new DbCharacter { Id = 4, BodyId = 14, IsArchived = true };
		var population = new[] { pc, npc, guest, archived, new DbCharacter { Id = 5 } }.AsQueryable();
		CollectionAssert.AreEqual(new[] { pc }, ProgModule.HookReviewPopulation(population, "pcs").ToArray());
		CollectionAssert.AreEqual(new[] { npc }, ProgModule.HookReviewPopulation(population, "npcs").ToArray());
		CollectionAssert.AreEqual(new[] { pc, npc, guest }, ProgModule.HookReviewPopulation(population, "characters").ToArray());
	}

	[TestMethod]
	public void Command_RequiresConfirmationAndRechecksRulesBeforeLoadingAnyone()
	{
		var world = new Mock<IFuturemud>();
		var pc = new Mock<ICharacter>();
		pc.SetupGet(x => x.Gameworld).Returns(world.Object);
		pc.SetupGet(x => x.PermissionLevel).Returns(PermissionLevel.SeniorAdmin);
		pc.SetupGet(x => x.OutputHandler).Returns(Mock.Of<IOutputHandler>());
		var hook = Mock.Of<IHook>(x => x.Name == "HarbourPass" && x.Id == 43);
		world.SetupGet(x => x.Hooks).Returns(new All<IHook> { hook });
		var filter = new Mock<IFutureProg>();
		filter.SetupGet(x => x.FunctionName).Returns("HarbourPlayerOnly");
		filter.SetupGet(x => x.ReturnType).Returns(ProgVariableTypes.Boolean);
		filter.Setup(x => x.MatchesParameters(It.IsAny<System.Collections.Generic.IEnumerable<ProgVariableTypes>>())).Returns(true);
		filter.SetupProperty(x => x.FunctionText, "return @candidate.pc");
		var rule = Mock.Of<IDefaultHook>(x => x.Hook == hook && x.PerceivableType == "Character" && x.EligibilityProg == filter.Object);
		world.SetupGet(x => x.DefaultHooks).Returns([rule]);
		Accept? proposal = null;
		pc.Setup(x => x.AddEffect(It.IsAny<IEffect>(), TimeSpan.FromSeconds(120)))
			.Callback<IEffect, TimeSpan>((effect, _) => proposal = (Accept)effect);
		void Request() => typeof(ProgModule).GetMethod("Hook", BindingFlags.NonPublic | BindingFlags.Static)!
			.Invoke(null, [pc.Object, "hook reapplydefault pcs HarbourPass"]);
		Request();
		Assert.IsNotNull(proposal);
		proposal.Proposal.Reject();
		Request();
		proposal!.Proposal.Expire();
		Request();
		filter.Object.FunctionText = "return false";
		proposal!.Proposal.Accept();
		Request();
		world.SetupGet(x => x.DefaultHooks).Returns([]);
		proposal!.Proposal.Accept();
		world.VerifyGet(x => x.SaveManager, Times.Never);
		world.Verify(x => x.TryGetCharacterForHookReview(It.IsAny<long>(), hook), Times.Never);

		// Confirm the same command on an identity that exists only in the database roster.
		using var db = new InMemoryDatabaseTestScope(new DbContextOptionsBuilder<MudSharp.Database.FuturemudDatabaseContext>()
			.UseInMemoryDatabase(Guid.NewGuid().ToString(), options => options.EnableNullChecks(false)).Options);
		db.Context.Characters.Add(new DbCharacter { Id = 123, BodyId = 321 });
		db.Context.SaveChanges();
		var offline = new Mock<ICharacter>();
		object output = false;
		filter.Setup(x => x.ExecuteWithStatus(out output, offline.Object)).Returns(true);
		offline.Setup(x => x.RemoveHook(hook)).Returns(true);
		world.Setup(x => x.TryGetCharacterForHookReview(123, hook)).Returns(offline.Object);
		world.SetupGet(x => x.SaveManager).Returns(Mock.Of<ISaveManager>());
		world.SetupGet(x => x.DefaultHooks).Returns([rule]);
		Request();
		proposal!.Proposal.Accept();
		offline.Verify(x => x.RemoveHook(hook), Times.Once);
		offline.VerifySet(x => x.HooksChanged = true, Times.Once);
	}
}
