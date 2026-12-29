#nullable enable

namespace MudSharp.GameItems.Cards;

/// <summary>Never let a delayed ordinary save overwrite an unresolved committed transfer.</summary>
public abstract partial class CardComponent : GameItemComponent
{
	protected CardComponent(IGameItem parent, IGameItemComponentProto prototype, bool temporary)
		: base(parent, prototype, temporary) { }
	protected CardComponent(Models.GameItemComponent row, IGameItem parent) : base(row, parent) { }
	protected CardComponent(GameItemComponent original, IGameItem parent, bool temporary)
		: base(original, parent, temporary) { }

	internal bool InDoubt { get; set; }
	public override void Save()
	{
		if (InDoubt)
		{
			Changed = false;
			return;
		}

		base.Save();
	}
}
