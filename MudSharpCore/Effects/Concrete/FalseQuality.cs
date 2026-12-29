#nullable enable
using MudSharp.Economy;
using MudSharp.Economy.Commerce;
using MudSharp.Economy.Currency;
using MudSharp.Framework.Revision;
using MudSharp.GameItems;
using MudSharp.RPG.Checks;
using MudSharp.Work.Crafts;

namespace MudSharp.Effects.Concrete;

/// <summary>One dressing of an object. A split lot shares the same impression and sale evidence.</summary>
public sealed class FalseQuality : Effect, IFalseQuality
{
	private readonly long _front;
	private readonly int _frontRevision;
	private readonly long _revealed;
	private readonly int _revealedRevision;
	private readonly DateTime _created;
	internal PurchaseEvidence? Sale { get; private set; }

	internal bool HasOutwardSkin => _front != 0;
	public Guid Impression { get; }
	public long CreatorId { get; }
	public ItemQuality RepresentedQuality { get; }
	public Difficulty DetectionDifficulty { get; }
	public override bool SavingEffect => true;
	protected override string SpecificEffectType => "FalseQuality";
	public static void InitialiseEffectType() => RegisterFactory("FalseQuality", (root, owner) => new FalseQuality(root, owner));

	internal FalseQuality(IGameItem item, long creator, ItemQuality quality, Difficulty difficulty,
		IGameItemSkin? front, IGameItemSkin? revealed) : base(item)
	{
		Impression = Guid.NewGuid();
		CreatorId = creator;
		RepresentedQuality = quality;
		DetectionDifficulty = difficulty;
		_front = front?.Id ?? 0;
		_frontRevision = front?.RevisionNumber ?? 0;
		_revealed = revealed?.Id ?? 0;
		_revealedRevision = revealed?.RevisionNumber ?? 0;
		_created = RuntimeClock.UtcNow;
	}

	private FalseQuality(XElement root, IPerceivable owner) : base(root, owner)
	{
		var data = root.Element("Claim")!;
		Impression = (Guid)data.Attribute("Id")!;
		CreatorId = (long)data.Attribute("Creator")!;
		RepresentedQuality = (ItemQuality)(int)data.Attribute("Quality")!;
		DetectionDifficulty = (Difficulty)(int)data.Attribute("Difficulty")!;
		_front = (long)data.Attribute("Skin")!;
		_frontRevision = (int)data.Attribute("Revision")!;
		_revealed = (long)data.Attribute("Revealed")!;
		_revealedRevision = (int)data.Attribute("RevealedRevision")!;
		_created = (DateTime)data.Attribute("Created")!;
		if (data.Element("Purchase") is { } evidence) Sale = PurchaseEvidence.Read(evidence);
	}

	protected override XElement SaveDefinition() => new("Claim",
		new XAttribute("Id", Impression), new XAttribute("Creator", CreatorId), new XAttribute("Created", _created),
		new XAttribute("Quality", (int)RepresentedQuality), new XAttribute("Difficulty", (int)DetectionDifficulty),
		new XAttribute("Skin", _front), new XAttribute("Revision", _frontRevision),
		new XAttribute("Revealed", _revealed), new XAttribute("RevealedRevision", _revealedRevision), Sale?.Save());

	internal static bool CanChangeFinish(IGameItem item) =>
		!item.IsInProtectedCustody && !CommercialBoard.Encumbered(item) &&
		!item.AffectedBy<ItemOnDisplayInShop>() && !PlayingCardCustody.ContainsReservation(item);

	public static bool Apply(IGameItem item, ICharacter creator, ItemQuality quality, Difficulty difficulty,
		long skinId = 0, long revealedId = 0, ICraft? craft = null)
	{
		if (!item.Gameworld.GetStaticBool("AppraisalEnabled") || !Enum.IsDefined(quality) || !Enum.IsDefined(difficulty) ||
		    creator.Id <= 0 || item.Deleted || item.Destroyed || item.IsItemType<ICurrencyPile>() ||
		    !CanChangeFinish(item) || item.EffectsOfType<IFalseQuality>().Any()) return false;

		var front = skinId == 0 ? null : item.Gameworld.ItemSkins.Get(skinId);
		var revealed = revealedId == 0 ? null : item.Gameworld.ItemSkins.Get(revealedId);

		bool Valid(IGameItemSkin? skin) => skin is { Status: RevisionStatus.Current } &&
			skin.ItemProto?.Id == item.Prototype.Id && (craft is null
				? skin.CanUseSkin(creator, item.Prototype)
				: skin.CanUseSkin(creator, item.Prototype, craft)).Truth;

		if (skinId != 0 && !Valid(front) || revealedId != 0 && !Valid(revealed)) return false;
		item.AddEffect(new FalseQuality(item, CharacterInstanceIdentityComparer.IdentityId(creator), quality, difficulty, front, revealed));
		return true;
	}

	public bool RecognisedBy(IPerceiver observer) => observer is ICharacter ch &&
		(ch.IsAdministrator() || CharacterInstanceIdentityComparer.IdentityId(ch) == CreatorId ||
		 ch.EffectsOfType<RecognisedQuality>().Any(x => x.Impression == Impression));

	internal void Recognise(ICharacter actor)
	{
		if (!RecognisedBy(actor)) actor.AddEffect(new RecognisedQuality(actor, Impression));
	}

	public IGameItemSkin? PresentationFor(IPerceiver observer)
	{
		if (!Gameworld.GetStaticBool("AppraisalEnabled")) return null;
		var known = RecognisedBy(observer);
		var id = known ? _revealed : _front;
		return id == 0 ? null : Gameworld.ItemSkins.Get(id, known ? _revealedRevision : _frontRevision);
	}

	internal void RecordPurchase(ICharacter seller, IShop shop, bool disclosed)
	{
		Sale = new PurchaseEvidence(Guid.NewGuid(), CharacterInstanceIdentityComparer.IdentityId(seller), shop.Id,
			RepresentedQuality, ((IGameItem)Owner).Quality, RecognisedBy(seller), disclosed, false);
		Changed = true;
	}

	internal void Acknowledge()
	{
		if (Sale is null) return;
		Sale = Sale with { Reported = true };
		Changed = true;
	}

	internal FalseQuality(FalseQuality original, IGameItem item) : base(item)
	{
		Impression = original.Impression;
		CreatorId = original.CreatorId;
		RepresentedQuality = original.RepresentedQuality;
		DetectionDifficulty = original.DetectionDifficulty;
		_front = original._front;
		_frontRevision = original._frontRevision;
		_revealed = original._revealed;
		_revealedRevision = original._revealedRevision;
		_created = original._created;
		Sale = original.Sale;
	}

	public override bool PreventsItemFromMerging(IGameItem effectOwnerItem, IGameItem targetItem) => true;

	public override IEffect? NewEffectOnItemMorph(IGameItem oldItem, IGameItem newItem) =>
		oldItem.Prototype.Id == newItem.Prototype.Id
			? new FalseQuality(this, newItem)
			: null;

	public override string Describe(IPerceiver voyeur) =>
		$"Presented as {RepresentedQuality.DescribeEnum()}, {DetectionDifficulty.DescribeEnum()} to detect. Creator #{CreatorId}, skin #{_front}, revealed #{_revealed}, {_created:u}. {Sale}";
}

internal sealed record PurchaseEvidence(Guid Reference, long Seller, long Shop, ItemQuality Represented,
	ItemQuality Actual, bool Knew, bool Disclosed, bool Reported)
{
	public XElement Save() => new("Purchase", new XAttribute("Reference", Reference),
		new XAttribute("Seller", Seller), new XAttribute("Shop", Shop), new XAttribute("Represented", (int)Represented),
		new XAttribute("Actual", (int)Actual), new XAttribute("Knew", Knew), new XAttribute("Disclosed", Disclosed),
		new XAttribute("Reported", Reported));

	public static PurchaseEvidence Read(XElement data) => new((Guid)data.Attribute("Reference")!,
		(long)data.Attribute("Seller")!, (long)data.Attribute("Shop")!, (ItemQuality)(int)data.Attribute("Represented")!,
		(ItemQuality)(int)data.Attribute("Actual")!, (bool)data.Attribute("Knew")!, (bool)data.Attribute("Disclosed")!,
		(bool)data.Attribute("Reported")!);
}

/// <summary>Remember this specific dressing, including portions separated before discovery.</summary>
public sealed class RecognisedQuality : Effect
{
	internal Guid Impression { get; }

	internal RecognisedQuality(ICharacter owner, Guid impression) : base(owner) => Impression = impression;
	private RecognisedQuality(XElement root, IPerceivable owner) : base(root, owner) =>
		Impression = (Guid)root.Element("Impression")!;

	public static void InitialiseEffectType() => RegisterFactory("RecognisedQuality", (root, owner) => new RecognisedQuality(root, owner));
	protected override string SpecificEffectType => "RecognisedQuality";
	public override bool SavingEffect => true;
	protected override XElement SaveDefinition() => new("Impression", Impression);
	public override string Describe(IPerceiver voyeur) => "Remembers a particular misrepresented item.";
}
