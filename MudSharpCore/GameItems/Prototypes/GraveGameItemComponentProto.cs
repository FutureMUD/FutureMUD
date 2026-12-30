#nullable enable

using MudSharp.Accounts;
using MudSharp.Framework.Revision;
using MudSharp.GameItems.Components;

namespace MudSharp.GameItems.Prototypes;

public class GraveGameItemComponentProto : ContainerGameItemComponentProto
{
	public long ShroudPrototypeId { get; private set; }
	public override string TypeDescription => "Grave";

	protected GraveGameItemComponentProto(IFuturemud world, IAccount originator) : base(world, originator, "Grave")
	{
		WeightLimit = 1000000000;
		MaximumContentsSize = SizeCategory.Titanic;
	}

	protected GraveGameItemComponentProto(MudSharp.Models.GameItemComponentProto proto, IFuturemud world) : base(proto, world)
	{
	}

	public new static void RegisterComponentInitialiser(GameItemComponentManager manager)
	{
		manager.AddBuilderLoader("grave", true, (world, account) => new GraveGameItemComponentProto(world, account));
		manager.AddDatabaseLoader("Grave", (proto, world) => new GraveGameItemComponentProto(proto, world));
		manager.AddTypeHelpInfo("Grave", "A fixed grave with a soil cover changed through crafts.",
			"Use shroud <item prototype|none> to select the shroud accepted by the grave.");
	}

	protected override void LoadFromXml(XElement root)
	{
		base.LoadFromXml(root);
		ShroudPrototypeId = (long?)root.Element("ShroudPrototypeId") ?? 0;
	}

	protected override string SaveToXml()
	{
		var root = XElement.Parse(base.SaveToXml());
		root.Add(new XElement("ShroudPrototypeId", ShroudPrototypeId));
		return root.ToString();
	}

	public override string ShowBuildingHelp => $"Use shroud <item prototype|none> to set the accepted shroud.\n{base.ShowBuildingHelp}";
	public override bool BuildingCommand(ICharacter actor, StringStack command)
	{
		if (command.IsFinished) { actor.Send(ShowBuildingHelp); return false; }
		if (!command.PeekSpeech().Equals("shroud", StringComparison.OrdinalIgnoreCase))
			return base.BuildingCommand(actor, command);
		command.PopSpeech();
		if (command.IsFinished) { actor.Send("Which shroud prototype, or none?"); return false; }
		var text = command.SafeRemainingArgument;
		if (text.Equals("none", StringComparison.OrdinalIgnoreCase)) ShroudPrototypeId = 0;
		else if (actor.Gameworld.ItemProtos.GetByIdOrName(text) is { } proto) ShroudPrototypeId = proto.Id;
		else { actor.Send("There is no such item prototype."); return false; }
		Changed = true;
		actor.Send("The grave's shroud prototype has been updated.");
		return true;
	}

	public override string ComponentDescriptionOLC(ICharacter actor) =>
		$"Grave component #{Id}r{RevisionNumber}: fixed in place. Shroud prototype {ShroudPrototypeId}.";

	public override IGameItemComponent CreateNew(IGameItem parent, ICharacter? loader = null, bool temporary = false) =>
		new GraveGameItemComponent(this, parent, temporary);

	public override IGameItemComponent LoadComponent(MudSharp.Models.GameItemComponent component, IGameItem parent) =>
		new GraveGameItemComponent(component, this, parent);

	public override IEditableRevisableItem CreateNewRevision(ICharacter initiator) =>
		CreateNewRevision(initiator, (proto, world) => new GraveGameItemComponentProto(proto, world));
}
