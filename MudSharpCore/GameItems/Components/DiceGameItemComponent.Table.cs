#nullable enable

using System.Globalization;
using MudSharp.GameItems.Cards;
using MudSharp.GameItems.Prototypes;

namespace MudSharp.GameItems.Components;

public partial class DiceGameItemComponent
{
	internal CardTable? Table { get; private set; }
	internal CardSession? Session { get; set; }
	private long _returnTo;
	internal override long ReturnTo => _returnTo;
	internal bool InPlay => InDoubt || Table is not null || WaitingForLender;
	// Preserve the exact legacy empty XML for the first compare-and-swap, including its whitespace.
	internal string SavedDefinition { get; private set; } = Serialize(null);
	internal static string Serialize(CardTable? table, long returnTo = 0) =>
		new XElement("Definition", returnTo == 0 ? null : new XAttribute("returnTo", returnTo), table?.Save())
			.ToString(SaveOptions.DisableFormatting);

	internal void Publish(CardTable? table, long returnTo = 0)
	{
		Table = table;
		_returnTo = returnTo;
		SavedDefinition = Serialize(table, returnTo);
	}

	internal bool Supports(TableGameRules rules, GameHandling? handling = null) =>
		TableGameEquipment.Matches(rules, DicePerItem, _prototype.Faces, _prototype.IsFair, handling);

	internal int Cast() => int.TryParse(Roll(), NumberStyles.None, CultureInfo.InvariantCulture, out var face) ? face : 0;

	internal int Cast(int desired, int degrees) => int.TryParse(
		RollWeighted(desired.ToString(CultureInfo.InvariantCulture), degrees), NumberStyles.None,
		CultureInfo.InvariantCulture, out var face) ? face : 0;

	internal string ExamineBalance(ICharacter character, out bool irregular)
	{
		var certain = Gameworld.GetCheck(RPG.Checks.CheckType.EvaluateDiceFairnessCheck)
			.Check(character, RPG.Checks.Difficulty.Normal).Outcome == RPG.Checks.Outcome.MajorPass;
		irregular = certain && !_prototype.IsFair;
		return certain ? DescribeFairness() : "You cannot tell whether the dice are evenly balanced.";
	}

	public override bool PreventsMerging(IGameItemComponent component) =>
		InPlay || component is DiceGameItemComponent { InPlay: true } || base.PreventsMerging(component);
	public override bool PreventsRepositioning() => InPlay;
	public override string WhyPreventsRepositioning() => WaitingForLender
		? " is waiting for its lender." : " is in play. End the game first.";
	public override bool PreventsMovement() => InPlay;
	public override string WhyPreventsMovement(ICharacter mover) => WaitingForLender
		? "Those dice are waiting for their lender." : "The dice are in play. End the game first.";
	public override void ForceMove()
	{
		Session?.Disband();
		ReleaseLoan();
	}

	public override void FinaliseLoad()
	{
		base.FinaliseLoad();
		if (Table is not null)
		{
			Gameworld.HeartbeatManager.SecondHeartbeat -= Recover;
			Gameworld.HeartbeatManager.SecondHeartbeat += Recover;
		}
	}

	private void Recover()
	{
		Gameworld.HeartbeatManager.SecondHeartbeat -= Recover;
		if (!Parent.Deleted && Table is not null && Session is null)
		{
			CardSession.Recover(this);
		}
	}

	public override void Delete()
	{
		Gameworld.HeartbeatManager.SecondHeartbeat -= Recover;
		Session?.Disband(destroyed: this);
		base.Delete();
	}

	public override void Quit()
	{
		Gameworld.HeartbeatManager.SecondHeartbeat -= Recover;
		Session?.Disband();
		base.Quit();
	}
}
