using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Character;
using MudSharp.Construction;
using MudSharp.Economy;
using MudSharp.Economy.Auctions;
using MudSharp.Economy.Banking;
using MudSharp.Economy.Property;
using MudSharp.Framework;
using MudSharp.Framework.Save;
using MudSharp.Framework.Scheduling;
using MudSharp.FutureProg;
using MudSharp.GameItems;
using MudSharp.TimeAndDate;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;
using DbAuctionHouse = MudSharp.Models.AuctionHouse;
using DbCharacterInstance = MudSharp.Models.CharacterInstance;
using DbPropertyLeaseOrder = MudSharp.Models.PropertyLeaseOrder;
using DbPropertySaleOrder = MudSharp.Models.PropertySaleOrder;
using DbStableStay = MudSharp.Models.StableStay;

namespace MudSharp_Unit_Tests;

[TestClass]
public class BootLoadingRegressionTests
{
	[TestMethod]
	[DataRow(true)]
	[DataRow(false)]
	public void NpcBoot_AssignedGuardIsCachedBeforePrincipalLogin_InEitherRowOrder(bool principalFirst)
	{
		var principal = new MudSharp.Models.Npc { CharacterId = 21 };
		var guard = new MudSharp.Models.Npc { CharacterId = 34, BodyguardCharacterId = 21 };
		var rows = principalFirst ? new[] { principal, guard } : new[] { guard, principal };
		var cached = new List<(long Guard, long Principal)>();
		var loaded = new HashSet<long>();
		ICharacter Load(long id)
		{
			Assert.IsTrue(loaded.Add(id), "An NPC was materialised twice.");
			return Mock.Of<ICharacter>(x => x.Id == id);
		}

		using var logins = Futuremud.NpcsForDirectLogin(rows, Load, (character, owner) =>
		{
			cached.Add((character.Id, owner));
			return true;
		}).GetEnumerator();

		Assert.IsTrue(logins.MoveNext());
		Assert.AreEqual(21L, logins.Current.Id);
		Assert.AreEqual((34L, 21L), cached.Single());
		Assert.IsFalse(logins.MoveNext());
	}

	[TestMethod]
	public void NpcBoot_DetachedCompanionLogsInOnce_OfflinePlayersGuardWaits()
	{
		MudSharp.Models.Npc[] rows =
		[
			new() { CharacterId = 10 },
			new() { CharacterId = 11, BodyguardCharacterId = 100 },
			new() { CharacterId = 12, BodyguardCharacterId = 101 }
		];
		var loaded = new Dictionary<long, ICharacter>();
		ICharacter Load(long id)
		{
			loaded.Add(id, Mock.Of<ICharacter>(actor => actor.Id == id));
			return loaded[id];
		}

		var logins = Futuremud.NpcsForDirectLogin(rows, Load, (_, owner) => owner == 101).ToList();

		Assert.AreEqual(3, loaded.Count);
		Assert.AreEqual(2, logins.Count);
		Assert.AreSame(loaded[10], logins[0]);
		Assert.AreSame(loaded[11], logins[1]);
	}

	[TestMethod]
	public void FinaliseWorldItemGraph_DrainsItemsDiscoveredThroughConnections()
	{
		var items = new List<IGameItem>();
		var connectedItem = new Mock<IGameItem>();
		connectedItem.SetupGet(x => x.Id).Returns(2L);
		var placedItem = new Mock<IGameItem>();
		placedItem.SetupGet(x => x.Id).Returns(1L);
		placedItem.Setup(x => x.FinaliseLoadTimeTasks())
			.Callback(() => items.Add(connectedItem.Object));
		items.Add(placedItem.Object);

		Futuremud.FinaliseWorldItemGraph(() => items.ToList());

		placedItem.Verify(x => x.FinaliseLoadTimeTasks(), Times.Once);
		connectedItem.Verify(x => x.FinaliseLoadTimeTasks(), Times.Once);
	}

    [TestMethod]
    public void TryGetCharacter_PreNpcBootPhase_ThrowsBeforeMaterialisingNewCharacter()
    {
        Futuremud futuremud = new(null);
        futuremud.SetCharacterMaterialisationBootPhase(CharacterMaterialisationBootPhase.Disallowed);

        Assert.ThrowsExactly<InvalidOperationException>(() => futuremud.TryGetCharacter(123L, true));
    }

    [TestMethod]
    public void TryGetCharacter_PreNpcBootPhase_ReturnsAlreadyLoadedActor()
    {
        Futuremud futuremud = new(null);
        Mock<ICharacter> actor = new();
        actor.SetupGet(x => x.Id).Returns(123L);
        actor.SetupGet(x => x.Name).Returns("Guard");
        futuremud.Add(actor.Object, true);
        futuremud.SetCharacterMaterialisationBootPhase(CharacterMaterialisationBootPhase.Disallowed);

        ICharacter result = futuremud.TryGetCharacter(123L, false);

        Assert.AreSame(actor.Object, result);
    }

    [TestMethod]
    public void ShouldLoadNpcAtBoot_ActiveStableStay_ReturnsFalse()
    {
        HashSet<long> activeStableMountIds = new() { 123L };

        bool result = Futuremud.ShouldLoadNpcAtBoot(123L, CharacterState.Awake, activeStableMountIds);

        Assert.IsFalse(result);
    }

    [TestMethod]
    public void ShouldLoadNpcAtBoot_NormalLivingNpc_ReturnsTrue()
    {
        HashSet<long> activeStableMountIds = new() { 456L };

        bool result = Futuremud.ShouldLoadNpcAtBoot(123L, CharacterState.Awake, activeStableMountIds);

        Assert.IsTrue(result);
    }

    [TestMethod]
    public void ActiveStablePrimaryMountIdentityIds_StabledSecondaryDoesNotSuppressPrimaryNpc()
    {
        var activeStays = new[]
        {
            new DbStableStay { MountId = 10L, MountInstanceId = null },
            new DbStableStay { MountId = 20L, MountInstanceId = 200L },
            new DbStableStay { MountId = 30L, MountInstanceId = 300L }
        };
        var instances = new[]
        {
            new DbCharacterInstance { Id = 200L, CharacterId = 20L, IsPrimary = true },
            new DbCharacterInstance { Id = 300L, CharacterId = 30L, IsPrimary = false }
        };

        var result = Futuremud.ActiveStablePrimaryMountIdentityIds(activeStays, instances);

        CollectionAssert.Contains(result.ToList(), 10L);
        CollectionAssert.Contains(result.ToList(), 20L);
        CollectionAssert.DoesNotContain(result.ToList(), 30L);
    }

    [TestMethod]
    public void PropertySaleOrder_DbConstructor_MatchesConsentWithoutDereferencingOwner()
    {
        Mock<IFuturemud> gameworld = new();
        Mock<IPropertyOwner> owner = new();
        owner.SetupGet(x => x.OwnerId).Returns(44L);
        owner.SetupGet(x => x.OwnerFrameworkItemType).Returns("Character");
        owner.SetupGet(x => x.Owner).Throws(new AssertFailedException("Owner should not be dereferenced during load."));

        Mock<IProperty> property = new();
        property.SetupGet(x => x.Gameworld).Returns(gameworld.Object);
        property.SetupGet(x => x.PropertyOwners).Returns(new[] { owner.Object });

        DbPropertySaleOrder dbitem = new()
        {
            Id = 1L,
            ReservePrice = 1200.0M,
            StartOfListing = "Never",
            DurationOfListingDays = 14.0,
            OrderStatus = (int)PropertySaleOrderStatus.Approved,
            PropertyOwnerConsentInfo = new XElement("Owners",
                new XElement("Owner",
                    new XAttribute("id", 44L),
                    new XAttribute("type", "Character"),
                    new XAttribute("consent", true))
            ).ToString()
        };

        PropertySaleOrder order = new(dbitem, gameworld.Object, property.Object);

        Assert.AreEqual(1, order.PropertyOwnerConsent.Count);
        Assert.IsTrue(order.PropertyOwnerConsent[owner.Object]);
    }

    [TestMethod]
    public void PropertyLeaseOrder_DbConstructor_MatchesConsentWithoutDereferencingOwner()
    {
        Mock<IUneditableAll<IFutureProg>> futureProgs = new();
        futureProgs.Setup(x => x.Get(It.IsAny<long>())).Returns((IFutureProg)null);

        Mock<IFuturemud> gameworld = new();
        gameworld.SetupGet(x => x.FutureProgs).Returns(futureProgs.Object);

        Mock<IPropertyOwner> owner = new();
        owner.SetupGet(x => x.OwnerId).Returns(55L);
        owner.SetupGet(x => x.OwnerFrameworkItemType).Returns("Character");
        owner.SetupGet(x => x.Owner).Throws(new AssertFailedException("Owner should not be dereferenced during load."));

        Mock<IProperty> property = new();
        property.SetupGet(x => x.Gameworld).Returns(gameworld.Object);
        property.SetupGet(x => x.PropertyOwners).Returns(new[] { owner.Object });
        property.SetupGet(x => x.LeaseOrder).Returns((IPropertyLeaseOrder)null);

        DbPropertyLeaseOrder dbitem = new()
        {
            Id = 2L,
            PricePerInterval = 75.0M,
            BondRequired = 200.0M,
            Interval = "14 Daily",
            MinimumLeaseDurationDays = 14.0,
            MaximumLeaseDurationDays = 60.0,
            AllowAutoRenew = true,
            AutomaticallyRelistAfterLeaseTerm = true,
            AllowLeaseNovation = true,
            RekeyOnLeaseEnd = false,
            ListedForLease = false,
            FeeIncreasePercentageAfterLeaseTerm = 0.0M,
            PropertyOwnerConsentInfo = new XElement("Owners",
                new XElement("Owner",
                    new XAttribute("id", 55L),
                    new XAttribute("type", "Character"),
                    new XAttribute("consent", false))
            ).ToString()
        };

        PropertyLeaseOrder order = new(dbitem, property.Object);

        Assert.AreEqual(1, order.PropertyOwnerConsent.Count);
        Assert.IsFalse(order.PropertyOwnerConsent[owner.Object]);
    }

    [TestMethod]
    public void AuctionHouse_DbConstructor_DefersCharacterResolutionUntilFinaliseLoading()
    {
        Mock<IEconomicZone> zone = new();
        zone.SetupGet(x => x.Id).Returns(1L);
        zone.SetupGet(x => x.Name).Returns("Central");

        Mock<IRoom> room = new();
        room.SetupGet(x => x.Id).Returns(2L);
        room.SetupGet(x => x.Name).Returns("Auction Floor");

        Mock<IBankAccount> profitsAccount = new();
        profitsAccount.SetupGet(x => x.Id).Returns(33L);
        profitsAccount.SetupGet(x => x.Name).Returns("Profits");
        profitsAccount.SetupGet(x => x.FrameworkItemType).Returns("BankAccount");

        Mock<IBankAccount> payoutAccount = new();
        payoutAccount.SetupGet(x => x.Id).Returns(44L);
        payoutAccount.SetupGet(x => x.Name).Returns("Seller Account");
        payoutAccount.SetupGet(x => x.FrameworkItemType).Returns("BankAccount");

        Mock<ICharacter> seller = new();
        seller.SetupGet(x => x.Id).Returns(22L);
        seller.SetupGet(x => x.Name).Returns("Seller");
        seller.SetupGet(x => x.FrameworkItemType).Returns("Character");

        Mock<IGameItem> item = new();
        item.SetupGet(x => x.Id).Returns(11L);
        item.SetupGet(x => x.Name).Returns("Sabre");
        item.SetupGet(x => x.FrameworkItemType).Returns("GameItem");

        Mock<IHeartbeatManager> heartbeatManager = new();
        All<IEconomicZone> economicZones = new();
        economicZones.Add(zone.Object);
        All<IRoom> rooms = new();
        rooms.Add(room.Object);
        All<IBankAccount> bankAccounts = new();
        bankAccounts.Add(profitsAccount.Object);
        bankAccounts.Add(payoutAccount.Object);
        All<IProperty> properties = new();

        IPostCharacterLoadFinalisable registeredFinalisable = null;
        Mock<IFuturemud> gameworld = new();
        gameworld.SetupGet(x => x.HeartbeatManager).Returns(heartbeatManager.Object);
        gameworld.SetupGet(x => x.EconomicZones).Returns(economicZones);
        gameworld.SetupGet(x => x.Rooms).Returns(rooms);
        gameworld.SetupGet(x => x.BankAccounts).Returns(bankAccounts);
        gameworld.SetupGet(x => x.Properties).Returns(properties);
        gameworld.Setup(x => x.TryGetItem(11L, true)).Returns(item.Object);
        gameworld.Setup(x => x.TryGetCharacter(22L, true)).Returns(seller.Object);
        gameworld.Setup(x => x.RegisterPostCharacterLoadFinalisable(It.IsAny<IPostCharacterLoadFinalisable>()))
            .Callback<IPostCharacterLoadFinalisable>(x => registeredFinalisable = x);

        DbAuctionHouse dbitem = new()
        {
            Id = 10L,
            Name = "Central Auction House",
            EconomicZoneId = zone.Object.Id,
            AuctionHouseRoomId = room.Object.Id,
            ProfitsBankAccountId = profitsAccount.Object.Id,
            AuctionListingFeeFlat = 1.0M,
            AuctionListingFeeRate = 0.05M,
            DefaultListingTime = 3600.0,
            Definition = new XElement("Definition",
                new XElement("ActiveItem",
                    new XAttribute("kind", "Item"),
                    new XAttribute("assetid", item.Object.Id),
                    new XAttribute("assettype", "GameItem"),
                    new XAttribute("sellerid", seller.Object.Id),
                    new XAttribute("sellertype", "Character"),
                    new XAttribute("payoutid", payoutAccount.Object.Id),
                    new XAttribute("payouttype", "BankAccount"),
                    new XAttribute("character", seller.Object.Id),
                    new XAttribute("item", item.Object.Id),
                    new XAttribute("price", 100.0M),
                    new XAttribute("buyout", 150.0M),
                    new XAttribute("list", "Never"),
                    new XAttribute("finish", "Never"),
                    new XAttribute("account", payoutAccount.Object.Id))
            ).ToString()
        };

        AuctionHouse house = new(dbitem, gameworld.Object);

        Assert.AreSame(house, registeredFinalisable);
        Assert.AreEqual(0, house.ActiveAuctionItems.Count());
        gameworld.Verify(x => x.TryGetCharacter(It.IsAny<long>(), It.IsAny<bool>()), Times.Never);

        house.FinaliseLoading();

        AuctionItem loadedItem = house.ActiveAuctionItems.Single();
        Assert.AreSame(seller.Object, loadedItem.Seller);
        Assert.AreSame(payoutAccount.Object, loadedItem.PayoutTarget);
        gameworld.Verify(x => x.TryGetCharacter(22L, true), Times.Once);
    }
}
