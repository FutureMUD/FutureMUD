#nullable enable

using MudSharp.Accounts;
using MudSharp.Framework.Revision;
using MudSharp.GameItems.Components;

namespace MudSharp.GameItems.Prototypes;

public sealed class OssuaryGameItemComponentProto : ContainerGameItemComponentProto
{
	public override string TypeDescription => "Ossuary";

	private OssuaryGameItemComponentProto(IFuturemud world, IAccount owner) : base(world, owner, "Ossuary")
	{
		WeightLimit = 200000000;
		MaximumContentsSize = SizeCategory.Titanic;
		ContentsPreposition = "on";
		Closable = false;
	}

	private OssuaryGameItemComponentProto(Models.GameItemComponentProto proto, IFuturemud world) : base(proto, world) { }

	public new static void RegisterComponentInitialiser(GameItemComponentManager manager)
	{
		manager.AddBuilderLoader("ossuary", true, (world, owner) => new OssuaryGameItemComponentProto(world, owner));
		manager.AddDatabaseLoader("Ossuary", (proto, world) => new OssuaryGameItemComponentProto(proto, world));
		manager.AddTypeHelpInfo("Ossuary", "Fixed custody for the skeletal remains of a recorded burial.",
			"Place permanently and assign the item with morgue policy <zone> ossuary <item id>. Keepers use grave lodge.");
	}

	public override string ComponentDescriptionOLC(ICharacter actor) =>
		$"Ossuary component #{Id}r{RevisionNumber}. Accepts recorded skeletal remains through grave lodge.";

	public override IGameItemComponent CreateNew(IGameItem parent, ICharacter? loader = null, bool temporary = false) =>
		new OssuaryGameItemComponent(this, parent, temporary);

	public override IGameItemComponent LoadComponent(Models.GameItemComponent component, IGameItem parent) =>
		new OssuaryGameItemComponent(component, this, parent);

	public override IEditableRevisableItem CreateNewRevision(ICharacter initiator) =>
		CreateNewRevision(initiator, (proto, world) => new OssuaryGameItemComponentProto(proto, world));
}
