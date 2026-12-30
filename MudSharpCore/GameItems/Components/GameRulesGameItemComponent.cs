#nullable enable

using MudSharp.GameItems.Cards;
using MudSharp.GameItems.Prototypes;

namespace MudSharp.GameItems.Components;

/// <summary>An optional physical copy of the same published rules used by the game command.</summary>
internal sealed class GameRulesGameItemComponent : GameItemComponent
{
	private GameRulesGameItemComponentProto _prototype;

	internal GameRulesGameItemComponent(GameRulesGameItemComponentProto proto, IGameItem parent, bool temporary)
		: base(parent, proto, temporary) => _prototype = proto;

	internal GameRulesGameItemComponent(Models.GameItemComponent row, GameRulesGameItemComponentProto proto,
		IGameItem parent) : base(row, parent) => _prototype = proto;

	private GameRulesGameItemComponent(GameRulesGameItemComponent original, IGameItem parent, bool temporary)
		: base(original, parent, temporary) => _prototype = original._prototype;

	public override IGameItemComponentProto Prototype => _prototype;
	protected override string SaveToXml() => "<Definition />";
	protected override void UpdateComponentNewPrototype(IGameItemComponentProto newProto) =>
		_prototype = (GameRulesGameItemComponentProto)newProto;
	public override IGameItemComponent Copy(IGameItem newParent, bool temporary = false) =>
		new GameRulesGameItemComponent(this, newParent, temporary);

	public override bool DescriptionDecorator(DescriptionType type) => type == DescriptionType.Full;
	public override string Decorate(IPerceiver voyeur, string name, string description, DescriptionType type,
		bool colour, PerceiveIgnoreFlags flags) => $"{description}\n{TableGameText.Guide(_prototype.Rules, voyeur)}";
}
