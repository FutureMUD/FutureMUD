#nullable enable

using MudSharp.Effects;
using MudSharp.RPG.Checks;

namespace MudSharp.Climate;

internal sealed class WeatherDisorientation : Effect, ICheckBonusEffect
{
	public WeatherDisorientation(ICharacter owner, double penalty) : base(owner) => CheckBonus = -penalty;
	private WeatherDisorientation(XElement root, IPerceivable owner) : base(root, owner) =>
		CheckBonus = (double)root.Element("Bonus")!;

	public static void InitialiseEffectType() =>
		RegisterFactory(nameof(WeatherDisorientation), (root, owner) => new WeatherDisorientation(root, owner));
	public override bool SavingEffect => true;
	protected override XElement SaveDefinition() => new("Bonus", CheckBonus);
	protected override string SpecificEffectType => "WeatherDisorientation";
	public double CheckBonus { get; }
	public bool AppliesToCheck(CheckType type) => type.IsGeneralActivityCheck();
	public override string Describe(IPerceiver voyeur) =>
		$"Disoriented by the weather ({CheckBonus.ToStringN2(voyeur)} to general activity checks).";
}
