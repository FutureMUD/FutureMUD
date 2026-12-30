#nullable enable

using MudSharp.Accounts;
using MudSharp.Framework.Revision;
using MudSharp.GameItems.Components;

namespace MudSharp.GameItems.Prototypes;

/// <summary>Only the card service can turn this initially empty grip into a detached physical card.</summary>
public sealed class PlayingCardGameItemComponentProto : GameItemComponentProto, IPlayingCardPrototype,
	IItemInteractionPermissionsPrototype, ITransientItemPolicyPrototype
{
	private PlayingCardGameItemComponentProto(IFuturemud world) : base(world, null!, "PlayingCard")
	{
		_name = "PlayingCard";
		Description = "A grip on a hand of cards or one detached playing card.";
	}

	private PlayingCardGameItemComponentProto(Models.GameItemComponentProto model, IFuturemud world) : base(model, world)
	{
	}

	public override string TypeDescription => "PlayingCard";
	public override bool ReadOnly => true;
	public override bool PreventManualLoad => true;

	public static void RegisterComponentInitialiser(GameItemComponentManager manager)
	{
		manager.AddDatabaseLoader("PlayingCard", (model, world) => new PlayingCardGameItemComponentProto(model, world));
		manager.AddTypeHelpInfo("PlayingCard", "A system-generated fan or detached playing card.",
			"Attach PlayingCardPack to a holdable item instead. The cards command creates and retires these items.");
	}

	public static void InitialiseItemType(IFuturemud world)
	{
		var component = world.ItemComponentProtos.OfType<PlayingCardGameItemComponentProto>().SingleOrDefault();
		if (component is null)
		{
			component = new PlayingCardGameItemComponentProto(world);
			world.Add(component);
			component.ChangeStatus(RevisionStatus.Current, "Automatically generated", null);
		}

		if (world.ItemProtos.Any(x => x.IsItemType<PlayingCardGameItemComponentProto>()))
		{
			return;
		}

		HoldableGameItemComponentProto.InitialiseItemType(world);
		var item = GameItemProto.CreatePlayingCard(world);
		world.Add(item);
		if (!item.IsItemType<HoldableGameItemComponentProto>())
		{
			item.AddComponent(world.ItemComponentProtos.Single(x => x is HoldableGameItemComponentProto));
		}

		item.AddComponent(component);
		item.ChangeStatus(RevisionStatus.Current, "Automatically generated", null);
	}

	internal static IGameItem NewGrip(IFuturemud world)
	{
		var prototype = world.ItemProtos.Single(x => x.IsItemType<PlayingCardGameItemComponentProto>());
		return prototype.CreateNew();
	}

	protected override void LoadFromXml(XElement root) { }
	protected override string SaveToXml() => "<Definition />";
	public override IGameItemComponent CreateNew(IGameItem parent, ICharacter? loader = null, bool temporary = false) =>
		new PlayingCardGameItemComponent(this, parent, temporary);
	public override IGameItemComponent LoadComponent(Models.GameItemComponent component, IGameItem parent) =>
		new PlayingCardGameItemComponent(component, this, parent);
	public override IEditableRevisableItem CreateNewRevision(ICharacter initiator) =>
		throw new NotSupportedException("Playing cards are generated from a pack.");
	public override string ComponentDescriptionOLC(ICharacter actor) => Description;
}
