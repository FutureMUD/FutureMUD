#nullable enable
using MudSharp.Accounts;
using MudSharp.Character;
using MudSharp.Framework;
using MudSharp.Framework.Revision;
using MudSharp.GameItems.Components;

namespace MudSharp.GameItems.Prototypes;

/// <summary>A report is writable only by successful market-report crafts.</summary>
public sealed class MarketReportGameItemComponentProto : GameItemComponentProto, IReadablePrototype
{
	public override string TypeDescription => "MarketReport";
	private MarketReportGameItemComponentProto(IFuturemud world, IAccount originator) : base(world, originator, "MarketReport") { }
	private MarketReportGameItemComponentProto(MudSharp.Models.GameItemComponentProto proto, IFuturemud world) : base(proto, world) { }

	public static void RegisterComponentInitialiser(GameItemComponentManager manager)
	{
		manager.AddBuilderLoader("marketreport", true, (world, account) => new MarketReportGameItemComponentProto(world, account));
		manager.AddDatabaseLoader("MarketReport", (proto, world) => new MarketReportGameItemComponentProto(proto, world));
		manager.AddTypeHelpInfo("MarketReport", "A readable, dated market survey produced by a craft.", "Use name and desc to edit this component.");
	}

	protected override void LoadFromXml(XElement root) { }
	protected override string SaveToXml() => "<Definition />";
	public override string ShowBuildingHelp => "Use name and desc to edit this component.";
	public override bool BuildingCommand(ICharacter actor, StringStack command) => base.BuildingCommand(actor, command);
	public override string ComponentDescriptionOLC(ICharacter actor) => $"Market report component #{Id}r{RevisionNumber}.";
	public override IGameItemComponent CreateNew(IGameItem parent, ICharacter? loader = null, bool temporary = false) =>
		new MarketReportGameItemComponent(this, parent, temporary);
	public override IGameItemComponent LoadComponent(MudSharp.Models.GameItemComponent component, IGameItem parent) =>
		new MarketReportGameItemComponent(component, this, parent);
	public override IEditableRevisableItem CreateNewRevision(ICharacter initiator) =>
		CreateNewRevision(initiator, (proto, world) => new MarketReportGameItemComponentProto(proto, world));
}
