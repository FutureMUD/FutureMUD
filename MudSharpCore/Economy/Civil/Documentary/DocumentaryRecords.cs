#nullable enable

using System.Globalization;
using MudSharp.Character.Name;
using MudSharp.Economy.Employment;
using MudSharp.Effects.Concrete;
using MudSharp.RPG.Law;
using MudSharp.TimeAndDate;

namespace MudSharp.Economy.Civil;

/// <summary>One opt-in court per economic zone. A zone needs no municipal simulation to use the register.</summary>
internal sealed record DocumentaryPolicy(long ZoneId, long AuthorityId, long Intake, long Court,
	long AdvanceLaw, long ReturnLaw)
{
	public long[] AdvanceShops { get; init; } = [];
	public long[] ReturnShops { get; init; } = [];
	public long[] RelatedLaws { get; init; } = [];
	public int AdvanceYears { get; init; } = 2;
	public int ReturnMonths { get; init; } = 6;
	public bool Accepts(string source, long shop) => source switch
	{
		"advance" or "verification" or "till" => AdvanceShops.Contains(shop),
		"return" or "inspection" or "comparison" or "assessment" => ReturnShops.Contains(shop),
		_ => false
	};

	public bool Primary(long lawId) => lawId > 0 && (lawId == AdvanceLaw || lawId == ReturnLaw);

	public bool InUse(long lawId) => Primary(lawId) &&
		(lawId == AdvanceLaw ? AdvanceShops.Length != 0 : ReturnShops.Length != 0);
}

internal sealed record DocumentaryExhibit(DocumentaryRecord Record, DocumentaryAct Submitted, long? Order = null);
internal sealed record ProductionOrder(long Shop, DocumentaryRequest Request, long Investigator, DocumentaryAct Issuer,
	string Due, string Reason, bool Executed = false);
internal sealed record CaseNote(DocumentaryAct Author, string Text, int? Exhibit = null);
internal sealed record DocumentaryPapers
{
	public DocumentaryExhibit[] Exhibits { get; init; } = [];
	public ProductionOrder[] Orders { get; init; } = [];
	public CaseNote[] Notes { get; init; } = [];

	public bool Contains(DocumentaryRecord record) => Exhibits.Any(x =>
		x.Record.Source == record.Source && x.Record.RecordId == record.RecordId &&
		x.Record.Version == record.Version && x.Record.Line == record.Line &&
		x.Record.Revision == record.Revision);

	public bool Interested(long id) => Exhibits.Any(x =>
		x.Record.Interests.Contains(id) || x.Record.Participants.Any(p => p.CharacterId == id) ||
		x.Record.Act.CharacterId == id || x.Submitted.CharacterId == id) ||
		Orders.Any(x => x.Investigator == id);

	public bool Supports(DocumentaryCharge charge)
	{
		if (charge.Exhibit < 1 || charge.Exhibit > Exhibits.Length) return false;
		var cited = Exhibits[charge.Exhibit - 1].Record;
		return Exhibits.Any(x =>
		{
			var record = x.Record;
			if (!record.Independent || record.Act.CharacterId == charge.Defendant ||
			    record.AccountKey != charge.Account || cited.AccountKey != charge.Account ||
			    record.ShopId != cited.ShopId || record.CurrencyId != cited.CurrencyId) return false;
			// A till proves physical disbursement, never the truth of an expense line.
			if (record.Source == "till") return cited.Source == "advance" && cited.Version == 0;
			if (record.Version != cited.Version) return false;
			return cited.Source switch
			{
				"advance" => record.Source == "verification" &&
					(record.SaleIds.Intersect(cited.SaleIds).Any() || record.Withdrawn),
				"return" => record.Source is "inspection" or "comparison" &&
					(cited.Line == 0 || record.SaleIds.Contains(cited.Line)),
				_ => true
			};
		});
	}

	public bool SameAccount(DocumentaryRecord record) => Exhibits.Length == 0 ||
		Exhibits[0].Record.AccountKey == record.AccountKey;
}

// A separate, small index survives the deletion of a forgiven native crime.
internal sealed record DocumentaryCharge(long ZoneId, long Receipt, long CrimeId, long LawId, long Defendant,
	long Officer, int Exhibit, string Account, string Reason);
internal sealed record RestitutionOrder(long Advance, long Shop, long Currency, decimal PermittedExpenses,
	long Judge, string Reason)
{
	public decimal Due(decimal entrusted, decimal returned) => Math.Max(0M, entrusted - PermittedExpenses - returned);
}

internal static class DocumentaryRegistry
{
	internal const string OfficeKind = "DocumentaryJustice";
	internal const string OfficeKey = "policy";
	internal const string ChargeKind = "DocumentaryCharge";
	internal const string ComplaintKind = "MunicipalJusticeComplaint";
	internal static string Key(long number) => number.ToString(CultureInfo.InvariantCulture);
	internal static long Identity(ICharacter actor) => CharacterInstanceIdentityComparer.IdentityId(actor);

	internal static IReadOnlyList<DocumentaryPolicy> Policies(IFuturemud world) =>
		CivilRegistry.For(world).All<DocumentaryPolicy>(OfficeKind);

	internal static DocumentaryPolicy? Policy(IFuturemud world, long zone) =>
		CivilRegistry.For(world).Get<DocumentaryPolicy>(zone, OfficeKind, OfficeKey);

	internal static bool Manages(ILaw law) => law?.Gameworld is { } world &&
		law.CrimeType is CrimeTypes.Embezzlement or CrimeTypes.TaxEvasion && Policies(world)
			.Any(x => x.AuthorityId == law.Authority.Id && x.InUse(law.Id));

	internal static MunicipalJusticeComplaint? Receipt(IFuturemud world, long zone, long number) =>
		CivilRegistry.For(world).Get<MunicipalJusticeComplaint>(zone, ComplaintKind, Key(number));

	internal static IEnumerable<MunicipalJusticeComplaint> Receipts(IFuturemud world, long zone) =>
		CivilRegistry.For(world).All<MunicipalJusticeComplaint>(ComplaintKind).Where(x => x.ZoneId == zone);

	internal static void Save(IFuturemud world, MunicipalJusticeComplaint receipt) =>
		CivilRegistry.For(world).Put(receipt.ZoneId, ComplaintKind, Key(receipt.Number), receipt);

	internal static DocumentaryCharge? Charge(ICrime crime)
	{
		if (crime.Gameworld is null || crime.Id <= 0) return null;
		var registry = CivilRegistry.For(crime.Gameworld);
		if (!registry.HasRecords(ChargeKind)) return null;
		foreach (var office in Policies(crime.Gameworld).Where(x => x.AuthorityId == crime.LegalAuthority.Id))
		{
			if (registry.Get<DocumentaryCharge>(office.ZoneId, ChargeKind, Key(crime.Id)) is { } charge)
				return charge;
		}
		return null;
	}

	internal static MunicipalJusticeComplaint? File(ICrime crime) => Charge(crime) is { } charge
		? Receipt(crime.Gameworld, charge.ZoneId, charge.Receipt) : null;

	internal static bool ManualOnly(ICrime crime) => Charge(crime) is not null || Manages(crime.Law);

	internal static bool HumanJudge(ICharacter actor) =>
		actor.IsPlayerCharacter || actor.AffectedBy<Switched>();

	internal static bool NativeDecision(ICharacter judge, ICrime crime, bool guilty, out string refusal)
	{
		refusal = "";
		if (!ManualOnly(crime)) return true;
		var id = Identity(judge);
		if (!HumanJudge(judge) || id == crime.CriminalId || id == crime.VictimId || id == crime.AccuserId ||
		    crime.WitnessIds.Contains(id) || MunicipalService.DocumentaryRepresentative(judge, crime) ||
		    File(crime) is { } receipt && Interested(judge, receipt))
		{
			refusal = "An independent magistrate must hear this case in person.";
			return false;
		}
		if (guilty && !Supported(crime) && !crime.WitnessMemories.Any(x => x.ReportDelivered &&
		    x.IdentityKnown && x.Reliability >= 0.8 &&
		    (x.Kind == CrimeWitnessSourceKind.Virtual || x.SourceId != crime.CriminalId)))
		{
			refusal = "The court needs independent corroboration before it may convict.";
			return false;
		}
		return true;
	}

	internal static bool Interested(ICharacter actor, MunicipalJusticeComplaint receipt)
	{
		var id = Identity(actor);
		return receipt.ReporterId == id || receipt.Papers.Interested(id) ||
		       receipt.Papers.Exhibits.Any(x => actor.Gameworld.Shops.Get(x.Record.ShopId)?.IsEmployee(actor) == true);
	}

	internal static DocumentaryAct Capture(ICharacter actor, string date, string capacity, IShop? shop = null)
	{
		var id = Identity(actor);
		var contract = shop?.ActiveEmploymentContracts().FirstOrDefault(x => x.Employee.Id == id);
		return new(id, actor.PersonalName.GetName(NameStyle.FullName),
			contract is null ? capacity : $"{capacity} ({contract.Role.DescribeEnum()})",
			contract?.Id, actor.Location.Id, date, RuntimeClock.UtcNow);
	}

	internal static bool Supported(ICrime crime) => Charge(crime) is { } charge &&
		Receipt(crime.Gameworld, charge.ZoneId, charge.Receipt)?.Papers.Supports(charge) == true;

	internal static RestitutionOrder? FinalOrder(IFuturemud world, long zone, long advance)
	{
		var key = $"advance/{advance}";
		var charge = CivilRegistry.For(world).All<DocumentaryCharge>(ChargeKind)
			.FirstOrDefault(x => x.ZoneId == zone && x.Account == key && x.LawId == Policy(world, zone)?.AdvanceLaw);
		if (charge is null || world.Crimes.Get(charge.CrimeId) is not { HasBeenFinalised: true, HasBeenConvicted: true } crime)
			return null;
		return MunicipalService.FinalRestitution(crime, charge);
	}
}
