#nullable enable

using System.Linq;
using System.Xml.Linq;
using MudSharp.Construction;
using MudSharp.Construction.Boundary;
using MudSharp.Framework;

namespace MudSharp.Effects.Concrete;

public sealed class StaffMapSpanEffect : Effect
{
	public StaffMapSpanEffect(IRoom owner, long exitId, StaffMapSpan span) : base(owner)
	{
		ExitId = exitId;
		Span = span;
	}

	private StaffMapSpanEffect(XElement root, IPerceivable owner) : base(root, owner)
	{
		var definition = root.Element("Effect");
		ExitId = (long?)definition?.Element("ExitId") ?? 0;
		Span = new StaffMapSpan((int?)definition?.Element("ExtraColumns") ?? 0,
			(int?)definition?.Element("ExtraRows") ?? 0);
	}

	public long ExitId { get; }
	public StaffMapSpan Span { get; }
	public override bool SavingEffect => true;
	protected override string SpecificEffectType => "StaffMapSpan";

	public static void InitialiseEffectType() =>
		RegisterFactory("StaffMapSpan", (definition, owner) => new StaffMapSpanEffect(definition, owner));

	public static IRoom OwnerFor(IRoomExit exit) => exit.Origin.Id < exit.Destination.Id ? exit.Origin : exit.Destination;

	public static StaffMapSpan SpanFor(IRoomExit exit) => exit.Exit.Id > 0 && exit.Exit is not ITransientExit
		? OwnerFor(exit).EffectsOfType<StaffMapSpanEffect>(effect => effect.ExitId == exit.Exit.Id).FirstOrDefault()?.Span ?? default
		: default;

	public override string Describe(IPerceiver voyeur) =>
		$"Staff map span for exit #{ExitId.ToString(voyeur)} adding {Span.ExtraColumns.ToString(voyeur)} columns and {Span.ExtraRows.ToString(voyeur)} rows";

	protected override XElement SaveDefinition() => new("Effect", new XElement("ExitId", ExitId),
		new XElement("ExtraColumns", Span.ExtraColumns), new XElement("ExtraRows", Span.ExtraRows));
}
