#nullable enable
using MudSharp.Economy.Appraisal;

namespace MudSharp.Work.Projects.Impacts;

internal sealed class MarketScoutingImpact : BaseImpact, ILabourImpactActionAtTick
{
	public MarketScoutingImpact(Models.ProjectLabourImpact impact, IFuturemud world) : base(impact, world) { }

	public MarketScoutingImpact(IProjectLabourRequirement labour, string name) : base(labour, "MarketScouting", name) { }

	private MarketScoutingImpact(MarketScoutingImpact source, IProjectLabourRequirement labour)
		: base(source, labour, "MarketScouting") { }

	protected override XElement SaveDefinition() => SaveDefinitionWithHoursReference(new XElement("Impact"));
	public override ILabourImpact Duplicate(IProjectLabourRequirement requirement) => new MarketScoutingImpact(this, requirement);
	public override string ShowFull(ICharacter actor) => "[Market Scouting] ".ColourName() + ShowToPlayer(actor);
	public override string ShowToPlayer(ICharacter actor) => "Scouting the assigned market while in its zone";

	public void DoAction(ICharacter character, IActiveProject project, IProjectLabourRequirement labour)
	{
		// A builder may duplicate an impact. Only the first can credit a project tick.
		if (ReferenceEquals(labour.LabourImpacts.OfType<MarketScoutingImpact>().FirstOrDefault(), this))
		{
			MarketKnowledge.ScoutingTick(character, project, labour);
		}
	}
}
