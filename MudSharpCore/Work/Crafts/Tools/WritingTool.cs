#nullable enable
using System;
using System.Xml.Linq;
using MudSharp.GameItems;
using MudSharp.GameItems.Interfaces;

namespace MudSharp.Work.Crafts.Tools;

/// <summary>A primed implement suitable for writing on paper.</summary>
public sealed class WritingTool : BaseTool
{
	private int _usesPerPhase = 1;
	private WritingTool(Models.CraftTool tool, ICraft craft, IFuturemud world) : base(tool, craft, world)
	{
		_usesPerPhase = Math.Max(1, (int?)XElement.Parse(tool.Definition).Element("Uses") ?? 1);
	}

	private WritingTool(ICraft craft, IFuturemud world) : base(craft, world) => UseToolDuration = false;

	public static void RegisterCraftTool()
	{
		CraftToolFactory.RegisterCraftToolType("WritingTool", (tool, craft, world) => new WritingTool(tool, craft, world));
		CraftToolFactory.RegisterCraftToolTypeForBuilders("writing", (craft, world) => new WritingTool(craft, world));
	}

	internal static bool CanWriteOnPaper(IWritingImplement? implement) => implement?.Primed == true &&
		implement.WritingImplementType is not (WritingImplementType.ComputerStylus or WritingImplementType.Stylus or WritingImplementType.Chisel);

	public override string ToolType => "WritingTool";
	public override string Name => "a primed writing implement";
	public override string HowSeen(IPerceiver voyeur) => $"a primed writing implement ({_usesPerPhase} uses per phase)";
	public override bool IsTool(IGameItem item) => CanWriteOnPaper(item?.GetItemType<IWritingImplement>());
	public override double ToolFitness(IGameItem item) => IsTool(item) ? 1.0 : 0.0;
	public override bool IsValid() => _usesPerPhase > 0;
	public override string WhyNotValid() => "Writing uses per phase must be positive.";
	protected override string SaveDefinition() => _usesPerPhase == 1 ? "<Definition />" :
		new XElement("Definition", new XElement("Uses", _usesPerPhase)).ToString();
	public override string BuilderHelpString => $"{base.BuilderHelpString}\n\t#3uses <number>#0 - writing implement uses charged per phase";

	public override bool BuildingCommand(ICharacter actor, StringStack command)
	{
		if (command.PopForSwitch() != "uses") return base.BuildingCommand(actor, command);
		if (command.IsFinished || !int.TryParse(command.PopSpeech(), out var uses) || uses <= 0 || !command.IsFinished)
		{
			actor.Send("Supply a positive whole number of writing uses.");
			return false;
		}
		_usesPerPhase = uses;
		ToolChanged = true;
		actor.Send("The writing uses per phase have been updated.");
		return true;
	}

	public override void UseTool(IGameItem item, TimeSpan phaseLength, bool hasFailed)
	{
		if (item.GetItemType<IWritingImplement>() is not { } implement || !CanWriteOnPaper(implement))
			throw new InvalidOperationException("The writing implement is no longer primed.");
		implement.Use(_usesPerPhase);
		base.UseTool(item, phaseLength, hasFailed);
	}
}
