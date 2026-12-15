using System;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Body;
using MudSharp.Character;
using MudSharp.Framework;
using MudSharp.Framework.Save;
using MudSharp.Health;
using MudSharp.Health.Wounds;
using Wound = MudSharp.Models.Wound;

#nullable enable

namespace MudSharp_Unit_Tests;

[TestClass]
[DoNotParallelize]
public class HealedWoundPersistenceTests
{
	private static Wound Row(long id) => new()
	{
		Id = id, OriginalDamage = 5, DamageType = (int)DamageType.Burning,
		WoundType = "SimpleOrganic", ExtraInformation = "<Definition/>"
	};

	private static (Mock<ISaveManager> Saves, Func<Wound, SimpleOrganicWound> Load) Fixture()
	{
		var world = new Mock<IFuturemud>();
		var saves = new Mock<ISaveManager>();
		world.SetupGet(x => x.SaveManager).Returns(saves.Object);
		world.SetupGet(x => x.BodypartPrototypes).Returns(new All<IBodypart>());
		var actor = new Mock<ICharacter>();
		var body = new Mock<IBody>();
		actor.SetupGet(x => x.Body).Returns(body.Object);
		actor.SetupGet(x => x.Gameworld).Returns(world.Object);
		body.SetupGet(x => x.Actor).Returns(actor.Object);
		body.SetupGet(x => x.Gameworld).Returns(world.Object);
		return (saves, row => new SimpleOrganicWound(actor.Object, row, world.Object, body.Object));
	}

	[TestMethod]
	public void SharedRemoval_AbortsPendingSavesThenFlushesAndDeletesOnlyHealedRowsOnce()
	{
		using var scope = new InMemoryDatabaseTestScope();
		var context = scope.Context;
		context.Wounds.AddRange(Row(10), Row(20), Row(30));
		context.SaveChanges();
		context.ChangeTracker.Clear();
		var (saves, load) = Fixture();
		var wounds = new[] { load(Row(10)), load(Row(20)), load(Row(40)), load(Row(0)) };
		var writes = 0;
		context.SavedChanges += (_, _) => writes++;
		saves.Setup(x => x.Flush()).Callback(() =>
		{
			foreach (var wound in wounds) saves.Verify(x => x.Abort(wound), Times.Once);
		});

		SimpleOrganicWound.DeleteHealedTogether(wounds);

		saves.Verify(x => x.Flush(), Times.Once);
		Assert.AreEqual(1, writes);
		context.ChangeTracker.Clear();
		CollectionAssert.AreEqual(new long[] { 30 }, context.Wounds.Select(x => x.Id).ToArray());
	}

	[TestMethod]
	public void UnsavedWounds_NeverFlushForAnIdentity()
	{
		var (saves, load) = Fixture();
		var wounds = new[] { load(Row(0)), load(Row(0)) };
		SimpleOrganicWound.DeleteHealedTogether(wounds);
		foreach (var wound in wounds) saves.Verify(x => x.Abort(wound), Times.Once);
		saves.Verify(x => x.Flush(), Times.Never);
	}

	[TestMethod]
	public void UnhealedOrUnrelatedWound_RejectsTheWholeBatchBeforeAbortingSaves()
	{
		var (saves, load) = Fixture();
		var healed = load(Row(1));
		var hurt = Row(2);
		hurt.CurrentDamage = 3;
		var other = Fixture().Load(Row(3));
		Assert.ThrowsExactly<InvalidOperationException>(() =>
			SimpleOrganicWound.DeleteHealedTogether([healed, load(hurt)]));
		Assert.ThrowsExactly<InvalidOperationException>(() =>
			SimpleOrganicWound.DeleteHealedTogether([healed, other]));
		saves.Verify(x => x.Abort(It.IsAny<ISaveable>()), Times.Never);
	}
}
