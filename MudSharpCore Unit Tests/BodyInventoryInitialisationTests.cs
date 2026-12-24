#nullable enable

using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Body;
using MudSharp.Body.Implementations;
using MudSharp.GameItems;
using MudSharp.GameItems.Interfaces;
using MudSharp.GameItems.Inventory;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace MudSharp_Unit_Tests;

[TestClass]
public class BodyInventoryInitialisationTests
{
	[TestMethod]
	[DataRow(false)]
	[DataRow(true)]
	public void RemoveWornItem_FreshOrRestoredOutfit_KeepsCustodyWhenWearEnds(bool restored)
	{
		var (body, item, holder, wearable) = WornItem();
		if (restored) holder.HeldBy = body;

		Assert.IsTrue(body.TryPrepareWornItemForHand(item.Object));
		wearable.SetupGet(x => x.WornBy).Returns((IBody)null!);
		Assert.AreSame(body, item.Object.InInventoryOf);

		// A removal callback that moves the item must remain authoritative.
		var recipient = Mock.Of<IBody>();
		holder.HeldBy = recipient;
		Assert.IsFalse(body.TryPrepareWornItemForHand(item.Object));
		Assert.AreSame(recipient, item.Object.InInventoryOf);
	}

	[TestMethod]
	public void RemoveWornItem_StaleWearRecord_DoesNotClaimMovedItem()
	{
		var (body, item, holder, wearable) = WornItem();
		var recipient = Mock.Of<IBody>();
		holder.HeldBy = recipient;
		Assert.IsFalse(body.TryPrepareWornItemForHand(item.Object));
		Assert.AreSame(recipient, holder.HeldBy);

		holder.HeldBy = null!;
		item.SetupGet(x => x.ContainedIn).Returns(Mock.Of<IGameItem>());
		Assert.IsFalse(body.TryPrepareWornItemForHand(item.Object));
		Assert.IsNull(holder.HeldBy);

		item.SetupGet(x => x.ContainedIn).Returns((IGameItem)null!);
		wearable.SetupGet(x => x.WornBy).Returns(recipient);
		Assert.IsFalse(body.TryPrepareWornItemForHand(item.Object));
		Assert.IsNull(holder.HeldBy);
	}

	private static (Body, Mock<IGameItem>, IHoldable, Mock<IWearable>) WornItem()
	{
		var body = TestObjectFactory.CreateUninitialized<Body>();
		SetNewCollection(body, "_wornItems");
		var item = new Mock<IGameItem>();
		var holder = new Mock<IHoldable>();
		holder.SetupProperty(x => x.HeldBy);
		var wearable = new Mock<IWearable>();
		wearable.SetupGet(x => x.WornBy).Returns(body);
		item.Setup(x => x.GetItemType<IHoldable>()).Returns(holder.Object);
		item.Setup(x => x.GetItemType<IWearable>()).Returns(wearable.Object);
		item.SetupGet(x => x.InInventoryOf).Returns(() => holder.Object.HeldBy ?? wearable.Object.WornBy);
		var worn = (List<(IGameItem, IWear, IWearlocProfile)>)body.WornItemsFullInfo;
		worn.Add((item.Object, Mock.Of<IWear>(), Mock.Of<IWearlocProfile>()));
		return (body, item, holder.Object, wearable);
	}

	[TestMethod]
	public void SetIDFromDatabase_ParentCharacterInsertionRegistersBodyIdentityWithoutAnotherSave()
	{
		var body = TestObjectFactory.CreateUninitialized<Body>();
		SetNewCollection(body, "_prosthetics");
		Assert.IsFalse(body.IdHasBeenRegistered);
		body.SetIDFromDatabase(new MudSharp.Models.Body { Id = 41 });
		Assert.IsTrue(body.IdHasBeenRegistered);
		// No gameworld/save manager is attached: an unregistered ID read would throw here.
		Assert.AreEqual(41L, body.Id);
		Assert.AreEqual(41L, body.Id);
	}

	[TestMethod]
	public void RecalculateItemHelpers_EmptyBodyWithoutLoadedInventory_InitialisesPublicInventoryViews()
	{
		var body = TestObjectFactory.CreateUninitialized<Body>();
		foreach (var fieldName in new[]
		         {
			         "_prosthetics",
			         "_wounds",
			         "_severedRoots",
			         "_wieldedItems",
			         "_heldItems",
			         "_wornItems",
			         "_implants",
			         "_bodyparts",
			         "_organs",
			         "_bones"
		         })
		{
			SetNewCollection(body, fieldName);
		}

		body.RecalculateItemHelpers();

		Assert.IsFalse(body.InventoryLoaded);
		Assert.AreEqual(0, body.WornItems.Count());
		Assert.AreEqual(0, body.DirectWornItems.Count());
		Assert.AreEqual(0, body.Outerwear.Count());
		Assert.AreEqual(0, body.ExposedItems.Count());
		Assert.AreEqual(0, body.ExternalItems.Count());
		Assert.AreEqual(0, body.ExternalItemsForOtherActors.Count());
		Assert.AreEqual(0, body.DirectItems.Count());
		Assert.AreEqual(0, body.CarriedItems.Count());
		Assert.AreEqual(0, body.ExposedBodyparts.Count());
		Assert.AreEqual(0, body.VisiblySeveredBodyparts.Count());
		Assert.AreEqual(0, body.ItemsWornAgainstSkin.Count());
	}

	private static void SetNewCollection(Body body, string fieldName)
	{
		var field = typeof(Body).GetField(fieldName, BindingFlags.Instance | BindingFlags.NonPublic);
		Assert.IsNotNull(field, $"Could not find Body field {fieldName}.");
		field.SetValue(body, Activator.CreateInstance(field.FieldType));
	}
}
