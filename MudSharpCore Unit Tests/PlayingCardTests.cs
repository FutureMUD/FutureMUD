#nullable enable

using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Character;
using MudSharp.Effects.Concrete;
using MudSharp.Framework;
using MudSharp.Framework.Revision;
using MudSharp.GameItems;
using MudSharp.GameItems.Cards;
using MudSharp.GameItems.Components;
using MudSharp.GameItems.Interfaces;
using MudSharp.GameItems.Prototypes;

namespace MudSharp_Unit_Tests;

[TestClass]
public class PlayingCardTests
{
	private static CardPackState Print(params string[] names) => CardPackState.Print(
		new PlayingCardPattern("blue vines", names.Select(name => new PlayingCardFace(name)).ToArray()));

	private static CardTable Open(CardPackState pack) => CardTable.Open(10, 0, 0, 1, 11, 100, pack);

	[TestMethod]
	public void LooseCard_InitialisesBeforeUnitManagerAndUsesTheGameWeightScale()
	{
		var world = new Mock<IFuturemud>(MockBehavior.Strict);
		world.SetupSequence(x => x.GetStaticConfiguration("BaseWeightUOMToKilograms"))
			.Returns("0.001").Returns("1").Returns("0").Returns((string)null!);
		Assert.AreEqual(2.0, GameItemProto.PlayingCardWeight(world.Object), 0.000001);
		Assert.AreEqual(0.002, GameItemProto.PlayingCardWeight(world.Object), 0.000001);
		Assert.AreEqual(0.0, GameItemProto.PlayingCardWeight(world.Object));
		Assert.AreEqual(0.0, GameItemProto.PlayingCardWeight(world.Object));
	}

	[TestMethod]
	public void LooseReturn_WhenThePersonalStockIsGone_DoesNotUseAnotherPlayersPileOfTheSameName()
	{
		var main = Print("ace");
		var table = Open(main);
		var owner = table.Join(2, 22);
		var personal = Print("queen", "queen");
		table.Admit(owner, 200, personal, "blue", true);
		table.Groups.Add(new CardGroup(1, "blue"));
		table = CardPackState.Load(main.Save()).Table!;
		var link = table.Packs.Single(x => x.Item == 200);
		Assert.AreEqual(owner.Number, table.ReturnPile(link).Owner);
		Assert.AreEqual(2, table.ReturnPile(link).Cards.Count);
		table.Leave(owner);
		table.Groups.Add(new CardGroup(0, "blue"));
		Assert.AreSame(table.Folded, table.ReturnPile(link));
		Assert.AreSame(table.Stock, table.ReturnPile(table.Packs[0]));
		Assert.IsTrue(table.Groups.Where(x => x.Name == "blue").All(x => x.Cards.Count == 0));
	}

	[TestMethod]
	public void Dragging_RechecksPackReservationBeforeMovingAnAlreadyAttachedTarget()
	{
		var player = Mock.Of<ICharacter>();
		var item = new Mock<IGameItem>();
		var pack = new Mock<IPlayingCardPack>();
		item.Setup(x => x.GetItemType<IPlayingCardPack>()).Returns(pack.Object);
		Assert.IsTrue(Dragging.AllowsItemMovement(player, item.Object));
		pack.SetupGet(x => x.InPlay).Returns(true);
		Assert.IsFalse(Dragging.AllowsItemMovement(player, item.Object));
		pack.SetupGet(x => x.InPlay).Returns(false);
		Assert.IsTrue(Dragging.AllowsItemMovement(player, item.Object));
	}

	[TestMethod]
	public void LockedDeal_CustodianCanRecoverShortPackWithoutRejoiningOrRecallingLooseCards()
	{
		var pack = Print("ace", "king", "knight");
		var table = Open(pack);
		var owner = table.Seats.Single();
		var next = table.Join(2, 22);
		var guest = table.Join(3, 33);
		var hand = table.Hand(owner);
		Assert.IsTrue(CardMoves.Deal(table.Stock, [hand], 2));
		var detached = CardMoves.Extract(pack, hand, 0, null)!;
		table.Leave(owner);
		table.ByInvitation = true;
		Assert.IsTrue(table.CanClose(owner.Actor, owner.Body));
		Assert.IsFalse(table.CanClose(owner.Actor, next.Body));
		Assert.IsTrue(table.CanClose(next.Actor, next.Body));
		Assert.IsFalse(table.CanClose(guest.Actor, guest.Body));
		var packs = new Dictionary<long, CardPackState> { [100] = pack };
		Assert.IsTrue(table.AccountsFor(packs));
		table.PackUp(packs);
		Assert.AreEqual(2, pack.Cards.Count);
		Assert.IsNull(pack.Reservation);
		Assert.IsFalse(pack.Cards.Contains(detached));
	}

	[TestMethod]
	public void Deal_IncompleteOrOverflowingDeal_MovesNothingAndDealsInRounds()
	{
		var pack = Print("a", "b", "c", "d", "e");
		var table = Open(pack);
		var a = table.Hand(table.Seats[0]);
		var b = table.Hand(table.Join(2, 22));
		var original = pack.Save();
		Assert.IsFalse(CardMoves.Deal(table.Stock, [a, b], 3));
		Assert.IsFalse(CardMoves.Deal(table.Stock, [a, b], int.MaxValue));
		Assert.IsFalse(CardMoves.Deal(table.Stock, [a, a], 1));
		Assert.AreEqual(original, pack.Save());
		Assert.IsTrue(CardMoves.Deal(table.Stock, [a, b], 2));
		CollectionAssert.AreEqual(new[] { pack.Cards[0].Id, pack.Cards[2].Id }, a.Cards.Select(c => c.Id).ToArray());
		CollectionAssert.AreEqual(new[] { pack.Cards[1].Id, pack.Cards[3].Id }, b.Cards.Select(c => c.Id).ToArray());
		Assert.AreEqual(pack.Cards[4].Id, table.Stock.Cards.Single().Id);
	}

	[TestMethod]
	public void CutMoveAndGather_PreserveBlockOrderAndLeaveOccupiedHandsAndPersonalPilesAlone()
	{
		var pack = Print("a", "b", "c", "d", "e");
		var table = Open(pack);
		var seat = table.Seats.Single();
		var privateWaste = new CardGroup(seat.Number, "waste");
		table.Groups.Add(privateWaste);
		var hand = table.Hand(seat);
		Assert.IsFalse(CardMoves.Cut(table.Stock, 5));
		Assert.IsTrue(CardMoves.Cut(table.Stock, 2));
		Assert.IsTrue(CardMoves.MoveTop(table.Stock, table.Common("centre"), 2));
		Assert.IsTrue(CardMoves.Deal(table.Stock, [hand], 2));
		Assert.IsTrue(CardMoves.Pass(hand, 1, privateWaste, true));
		table.Gather();
		CollectionAssert.AreEqual(new[] { 1, 2, 3 }.Select(i => pack.Cards[i].Id).ToArray(),
			table.Stock.Cards.Select(x => x.Id).ToArray());
		Assert.AreEqual(pack.Cards[4].Id, hand.Cards.Single().Id);
		Assert.IsTrue(privateWaste.Cards.Single().Up);
		table.Leave(seat);
		Assert.AreEqual(2, table.Folded.Cards.Count);
		Assert.IsFalse(table.Folded.Cards.Any(x => x.Up));
		Assert.IsTrue(table.Groups.All(x => x.Owner != seat.Number));
	}

	[TestMethod]
	public void RandomDiscardAndSwap_DuplicateFacesKeepIndependentIdentitiesAndSeats()
	{
		var pack = Print("ace", "ace", "ace", "ace", "ace", "ace", "ace");
		var table = Open(pack);
		var a = table.Hand(table.Seats[0]);
		var b = table.Hand(table.Join(2, 22));
		CardMoves.Deal(table.Stock, [a, b], 3);
		Assert.IsTrue(CardMoves.Random(a, b, 1));
		Assert.AreEqual(2, a.Cards.Count);
		Assert.AreEqual(4, b.Cards.Count);
		var before = pack.Save();
		Assert.IsFalse(CardMoves.Random(a, b, 3));
		Assert.IsFalse(CardMoves.Random(a, a, 1));
		Assert.AreEqual(before, pack.Save());
		var moved = b.Cards.ToArray();
		Assert.IsTrue(CardMoves.Swap(a, b));
		CollectionAssert.AreEqual(moved, a.Cards);
		Assert.AreSame(a, table.Hand(table.Seats[0]));
		Assert.IsTrue(CardMoves.Random(a, table.Folded, 4));
		Assert.AreEqual(4, table.Folded.Cards.Select(c => c.Id).Distinct().Count());
		Assert.IsTrue(table.AccountsFor(new Dictionary<long, CardPackState> { [100] = pack }));
	}

	[TestMethod]
	public void SixPacks_MixPlayRecoverAndClose_KeepEveryOriginalContribution()
	{
		var packs = Enumerable.Range(100, 6).ToDictionary(i => (long)i, _ => CardPackState.Print(PlayingCardPattern.French()));
		var table = Open(packs[100]);
		var guest = table.Join(2, 22);
		foreach (var (id, pack) in packs.Skip(1))
		{
			table.Admit(guest, id, pack, $"blue{id}");
			Assert.IsTrue(CardMoves.MoveTop(table.Common($"blue{id}"), table.Stock, 52));
		}

		Assert.AreEqual(312, table.Stock.Cards.Count);
		CardMoves.Shuffle(table.Stock);
		var hands = table.Seats.Select(table.Hand).ToArray();
		CardMoves.Deal(table.Stock, hands, 5);
		CardMoves.Pass(hands[1], 0, table.Common("centre"), true);
		table.Seats[1] = guest with { ReservedUntil = new DateTime(2030, 2, 1, 12, 30, 0, DateTimeKind.Utc) };
		var recovered = packs.ToDictionary(x => x.Key, x => CardPackState.Load(x.Value.Save()));
		var reloaded = recovered[100].Table!;
		Assert.AreEqual(packs[100].Save(), recovered[100].Save());
		Assert.IsTrue(reloaded.AccountsFor(recovered));
		Assert.IsTrue(reloaded.Common("centre").Cards.Single().Up);
		Assert.AreEqual(table.Seats[1].ReservedUntil, reloaded.Seats[1].ReservedUntil);
		foreach (var pack in recovered.Values)
		{
			Assert.IsTrue(CardPersistence.Fits(pack.Save()));
		}

		reloaded.PackUp(recovered);
		foreach (var pair in recovered)
		{
			Assert.IsNull(pair.Value.Reservation);
			Assert.IsNull(pair.Value.Table);
			CollectionAssert.AreEquivalent(packs[pair.Key].Cards, pair.Value.Cards);
		}
	}

	[TestMethod]
	public void SwitchAndDeparture_SameFaceKeepsSeparateOriginAndMarkAndLeavesOnlyOnePortableCard()
	{
		var pack = Print("king", "two", "three");
		var other = Print("king");
		var original = pack.Cards[0];
		var replacement = other.Cards.Single() with { Mark = "a crease" };
		other.Cards.Clear();
		var table = Open(pack);
		var guest = table.Join(2, 22);
		var hand = table.Hand(guest);
		CardMoves.Deal(table.Stock, [hand], 2);
		var loose = CardMoves.Extract(pack, hand, 0, replacement);
		Assert.AreEqual(original, loose);
		Assert.AreEqual(2, hand.Cards.Count);
		Assert.AreEqual(replacement.Id, hand.Cards[0].Id);
		Assert.IsNull(CardMoves.Extract(pack, hand, 0, replacement));
		table.Leave(guest);
		Assert.AreEqual(2, table.Folded.Cards.Count);
		table.Gather();
		var all = new Dictionary<long, CardPackState> { [100] = pack };
		Assert.IsTrue(table.AccountsFor(all));
		table.PackUp(all);
		var restored = CardPackState.Load(pack.Save());
		Assert.AreEqual(3, restored.Cards.Count);
		Assert.IsFalse(restored.Cards.Contains(original));
		Assert.AreEqual(replacement, restored.Cards.Single(x => x.Origin == other.Printing));
		Assert.IsTrue(CardMoves.Insert(other, null, original));
		Assert.IsFalse(CardMoves.Insert(other, null, original));
		Assert.AreEqual(original, CardPackState.Load(other.Save()).Cards.Single());
	}

	[TestMethod]
	public void ExtractOnlyCard_RemoveAndReopenEmptyPack_DoesNotReprintAnything()
	{
		var pack = Print("one");
		var table = Open(pack);
		var hand = table.Hand(table.Seats[0]);
		CardMoves.Deal(table.Stock, [hand], 1);
		var loose = CardMoves.Extract(pack, hand, 0, null);
		Assert.IsNotNull(loose);
		table.PackUp(new Dictionary<long, CardPackState> { [100] = pack });
		var next = CardPackState.Load(pack.Save());
		Assert.AreEqual(0, Open(next).Stock.Cards.Count);
		var card = PlayingCard.Load(XElement.Parse(PlayingCardGameItemComponent.Save(loose)).Element("Card")!);
		Assert.IsTrue(CardMoves.Insert(next, next.Table!.Stock, card));
		Assert.AreEqual(loose, next.Cards.Single());
	}

	[TestMethod]
	public void AccountFor_DuplicateOrContradictoryLocation_DoesNotCommit()
	{
		var pack = Print("one", "two");
		var original = Open(pack);
		var candidate = pack.Copy();
		var attempt = candidate.Table!;
		var all = new Dictionary<long, CardPackState> { [100] = candidate };
		Assert.IsTrue(attempt.AccountsFor(all));
		attempt.Stock.Cards[0] = attempt.Stock.Cards[1];
		Assert.IsFalse(attempt.AccountsFor(all));
		Assert.AreNotEqual(original.Stock.Cards[0].Id, original.Stock.Cards[1].Id);
		candidate.Cards.Add(candidate.Cards[0]);
		Assert.ThrowsExactly<InvalidOperationException>(() => CardPackState.Load(candidate.Save()));
	}

	[TestMethod]
	public void CommitAcknowledgementLost_ReconcilesWholeWriteSetOrPreservesTheShell()
	{
		var world = Mock.Of<IFuturemud>();
		var manager = new GameItemComponentManager();
		var proto = (PlayingCardGameItemComponentProto)manager.GetProto(new MudSharp.Models.GameItemComponentProto
		{
			Id = 10, Name = "support", Type = "PlayingCard", Definition = "<Definition />",
			EditableItem = new MudSharp.Models.EditableItem { RevisionStatus = (int)RevisionStatus.Current }
		}, world)!;
		var parent = Mock.Of<IGameItem>(x => x.Gameworld == world);
		var pack = Print("king");
		var original = pack.Cards[0];
		var before = pack.Save();
		pack.Cards.Clear();
		var after = pack.Save();
		var shell = PlayingCardGameItemComponent.Save(null);
		var detached = PlayingCardGameItemComponent.Save(original);
		foreach (var mode in new[] { "before", "after", "partial", "offline" })
		{
			var item = new PlayingCardGameItemComponent(proto, parent, true);
			var current = before;
			CardPersistence.Change[] changes =
			[
				new(item, before, after, () => current = after),
				CardPersistence.Update(item, original)
			];
			var applied = CardPersistence.RecoverCommit(changes, () => mode switch
			{
				"before" => [before, shell],
				"after" => [after, detached],
				"partial" => [before, detached],
				_ => throw new InvalidOperationException()
			});
			Assert.AreEqual(mode == "after", applied);
			Assert.AreEqual(mode is "partial" or "offline", item.InDoubt);
			Assert.AreEqual(mode == "before", item.RetireOnLogout);
			Assert.AreEqual(1, CardPackState.Load(current).Cards.Count + (item.Card is null ? 0 : 1));
			Assert.AreEqual(applied ? original : null, item.Card);
		}
	}

	[TestMethod]
	public void CopyPreflight_NestedLooseCardRefusesCopyWithoutPublishingEarlierItems()
	{
		var ordinary = Mock.Of<IGameItem>();
		var loose = new Mock<IGameItem>();
		loose.Setup(x => x.IsItemType<IPlayingCard>()).Returns(true);
		var bag = new Mock<IGameItem>();
		bag.SetupGet(x => x.DeepItems).Returns([bag.Object, ordinary, loose.Object]);
		Assert.IsTrue(PlayingCardCustody.PreventsCopy(bag.Object));
		bag.Verify(x => x.DeepCopy(It.IsAny<bool>(), It.IsAny<bool>()), Times.Never);
		bag.SetupGet(x => x.DeepItems).Returns([bag.Object, ordinary]);
		Assert.IsFalse(PlayingCardCustody.PreventsCopy(bag.Object));
	}

	[TestMethod]
	public void Printing_ValidIndividualLabelsButOversizedInstance_RejectsBeforeCreation()
	{
		var face = new PlayingCardFace(new string('海', 32), new string('水', 32), new string('山', 80));
		var pattern = new PlayingCardPattern(new string('石', 80),
			Enumerable.Repeat(face, PlayingCardPattern.MaximumCards).ToArray());
		Assert.IsTrue(pattern.IsValid);
		Assert.IsFalse(PlayingCardPackGameItemComponentProto.CanPrint(pattern));
		Assert.IsTrue(PlayingCardPackGameItemComponentProto.CanPrint(pattern with { Faces = [face] }));
		Assert.IsTrue(CardPersistence.Fits(new string('x', 65535)));
		Assert.IsFalse(CardPersistence.Fits(new string('x', 65536)));
	}

	[TestMethod]
	public void RuntimeComponents_LoadAFanAndActualCard_OnlyTheGripRetiresAndContentsStayPrivate()
	{
		var world = Mock.Of<IFuturemud>();
		var manager = new GameItemComponentManager();
		var proto = manager.GetProto(new MudSharp.Models.GameItemComponentProto
		{
			Id = 10, Name = "support", Type = "PlayingCard", Definition = "<Definition />",
			EditableItem = new MudSharp.Models.EditableItem { RevisionStatus = (int)RevisionStatus.Current }
		}, world)!;
		Assert.IsTrue(proto.PreventManualLoad);
		var parent = Mock.Of<IGameItem>(x => x.Gameworld == world);
		PlayingCardGameItemComponent Load(PlayingCard? card) =>
			(PlayingCardGameItemComponent)proto.LoadComponent(new MudSharp.Models.GameItemComponent
				{ Definition = PlayingCardGameItemComponent.Save(card) }, parent);
		var pack = Print("king");
		var table = Open(pack);
		var fan = Load(null);
		fan.Bind(table.Id, table.Seats[0]);
		Assert.IsTrue(fan.RetireOnLoad && fan.RetireOnLogout);
		Assert.IsTrue(fan.Restrictions.HasFlag(ItemInteractionRestriction.Give));
		Assert.IsTrue(fan.Restrictions.HasFlag(ItemInteractionRestriction.Put));
		var loose = Load(pack.Cards[0]);
		Assert.IsFalse(loose.IsFan || loose.RetireOnLogout || loose.RetireOnLoad);
		Assert.AreEqual(ItemInteractionRestriction.None, loose.Restrictions);
		Assert.AreEqual(pack.Cards[0], loose.Card);
	}
}
