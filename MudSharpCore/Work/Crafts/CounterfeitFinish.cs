#nullable enable
using MudSharp.Effects.Concrete;
using MudSharp.Framework.Revision;
using MudSharp.GameItems;
using MudSharp.RPG.Checks;

namespace MudSharp.Work.Crafts;

internal sealed record CounterfeitFinish(ItemQuality Quality, Difficulty Difficulty, long Front, long Revealed)
{
	public XElement Save() => new("Counterfeit", new XAttribute("Quality", (int)Quality),
		new XAttribute("Difficulty", (int)Difficulty), new XAttribute("Skin", Front), new XAttribute("Revealed", Revealed));

	public static CounterfeitFinish? Read(XElement? data) => data is null ? null : new(
		(ItemQuality)(int)data.Attribute("Quality")!, (Difficulty)(int)data.Attribute("Difficulty")!,
		(long?)data.Attribute("Skin") ?? 0, (long?)data.Attribute("Revealed") ?? 0);

	public bool Valid(IFuturemud world, long prototype)
	{
		bool Compatible(long id) => id == 0 || world.ItemSkins.Get(id) is { Status: RevisionStatus.Current } skin &&
			skin.ItemProto?.Id == prototype;
		return prototype > 0 && Enum.IsDefined(Quality) && Enum.IsDefined(Difficulty) &&
		       Compatible(Front) && Compatible(Revealed) && (Front == 0 || Front != Revealed);
	}

	public static CounterfeitFinish? Parse(ICharacter actor, StringStack command, long prototype)
	{
		var front = 0L;
		var revealed = 0L;
		if (!command.PopSpeech().TryParseEnum<ItemQuality>(out var quality) || !Enum.IsDefined(quality) ||
		    !command.PopSpeech().TryParseEnum<Difficulty>(out var difficulty) || !Enum.IsDefined(difficulty) ||
		    !command.IsFinished && !long.TryParse(command.PopSpeech(), out front) ||
		    !command.IsFinished && !long.TryParse(command.PopSpeech(), out revealed) || !command.IsFinished)
		{
			actor.OutputHandler.Send("Specify an apparent quality, a detection difficulty and optional outward and revealed skin ids.");
			return null;
		}

		var finish = new CounterfeitFinish(quality, difficulty, front, revealed);
		if (!finish.Valid(actor.Gameworld, prototype))
		{
			actor.OutputHandler.Send("Set the item first and use distinct current skins belonging to that prototype, or zero for no skin.");
			return null;
		}

		actor.OutputHandler.Send($"The finish will present {quality.Describe().ColourName()} workmanship, {difficulty.DescribeEnum().ColourName()} to detect.");
		return finish;
	}

	public string Describe(IPerceiver viewer) =>
		$"presented as {Quality.Describe().ColourName()} ({Difficulty.DescribeEnum().ColourName()}, outward skin #{Front.ToString("N0", viewer)}, revealed skin #{Revealed.ToString("N0", viewer)})";

	public void Apply(IGameItem item, ICharacter actor, ICraft craft)
	{
		if (!FalseQuality.Apply(item, actor, Quality, Difficulty, Front, Revealed, craft))
			actor.OutputHandler.Send("The finish fails to take. The underlying object is unchanged.");
	}
}
