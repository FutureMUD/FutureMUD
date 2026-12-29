#nullable enable

using Microsoft.EntityFrameworkCore;
using MudSharp.Database;
using MudSharp.Economy.Advances;
using MudSharp.Economy.Currency;
using MudSharp.Economy.Lending;
using MudSharp.NPC.AI;
using MudSharp.RPG.Law;
using MudSharp.TimeAndDate;

namespace MudSharp.Economy.Civil;

internal sealed partial class DocumentaryDesk
{
	internal static bool MayCharge(DocumentaryPolicy settings, DocumentaryRecord record, long accused,
		long lawId, CrimeTypes type)
	{
		if (!settings.Accepts(record.Source, record.ShopId) || accused <= 0 || lawId <= 0) return false;
		return type switch
		{
			CrimeTypes.Embezzlement => lawId == settings.AdvanceLaw && record.Source == "advance" &&
				record.Act.CharacterId == accused,
			CrimeTypes.TaxEvasion => lawId == settings.ReturnLaw && record.Source == "return" &&
				record.Act.CharacterId > 0 && record.Participants.Any(x => x.CharacterId == accused),
			_ => settings.RelatedLaws.Contains(lawId) && Related(type)
		};
	}

	internal static bool Duplicate(IEnumerable<DocumentaryCharge> charges, long zone, string account,
		long defendant, long law) => charges.Any(x => x.ZoneId == zone && x.Account == account &&
			x.Defendant == defendant && x.LawId == law);

	internal static bool Timely(DocumentaryPolicy limits, DocumentaryRecord record, MudDateTime occurred,
		IFuturemud world)
	{
		// Physical disbursements and tax periods need not use the same calendar.
		if (occurred > CurrentIn(occurred)) return false;
		var advance = record.AccountKey.StartsWith("advance/", StringComparison.Ordinal);
		var anchor = advance ? record.FirstStatement : record.PeriodEnd;
		if (anchor is null || !MudDateTime.TryParseStored(anchor, world, out var start, out _)) return false;
		return WithinPeriod(CurrentIn(start), start, advance
			? MudTimeSpan.FromYears(limits.AdvanceYears)
			: MudTimeSpan.FromMonths(limits.ReturnMonths));
	}

	private static MudDateTime CurrentIn(MudDateTime instant) =>
		new(instant.Calendar.CurrentDate, instant.Clock.CurrentTime, instant.Clock.PrimaryTimezone);

	internal static bool WithinPeriod(MudDateTime now, MudDateTime start, MudTimeSpan period) =>
		now.Calendar.Id == start.Calendar.Id && now.Clock.Id == start.Clock.Id && now >= start && now < start + period;

	private string Charge(MunicipalJusticeComplaint receipt, StringStack args)
	{
		if (!Desk || !Investigator || receipt.ReporterId == Id || receipt.CrimeId.HasValue ||
		    receipt.State != "Investigating" || !int.TryParse(args.PopSpeech(), out var index) ||
		    index <= 0 || index > receipt.Papers.Exhibits.Length)
			return "An independent charging officer must choose an exhibit from an open investigation.";
		var record = receipt.Papers.Exhibits[index - 1].Record;
		var target = args.PopSpeech();
		if (!long.TryParse(args.PopSpeech(), out var lawId) ||
		    Authority.Laws.SingleOrDefault(x => x.Id == lawId) is not { } law || !Valid(args.SafeRemainingArgument))
			return "Give the subject, law number and grounds of up to 500 characters.";
		var reason = args.SafeRemainingArgument;
		var accused = long.TryParse(target.TrimStart('#'), out var named)
			? receipt.Papers.Exhibits.Any(x => x.Record.Participants.Any(y => y.CharacterId == named))
				? World.TryGetCharacter(named, true) : null
			: actor.TargetActor(target);
		if (accused is null) return "Name someone here or use an identity recorded on an exhibit.";
		var defendant = DocumentaryRegistry.Identity(accused);
		if (defendant == Id || !MayCharge(policy, record, defendant, lawId, law.CrimeType) ||
		    World.Shops.Get(record.ShopId) is not { } shop || shop.IsEmployee(actor) ||
		    shop.EconomicZone.Id != policy.ZoneId || shop.Currency.Id != record.CurrencyId ||
		    receipt.Papers.Exhibits.Any(x => x.Record.Interests.Contains(Id) ||
				x.Record.Participants.Any(p => p.CharacterId == Id)) ||
		    Role?.CanAccuseOfCrime(actor, accused, law) != true || !law.IsCrime(accused, null, null, "manual") ||
		    policy.Primary(lawId) && law.CanBeAppliedAutomatically)
			return "Check the charge, the recorded participants and your authority over this matter.";
		if (record.Act.Utc is not DateTime utc || utc > RuntimeClock.UtcNow ||
		    !MudDateTime.TryParseStored(record.Act.Date, World, out var occurred, out _) ||
		    World.Rooms.Get(record.Act.RoomId) is not { } room || !Authority.EnforcementZones.Contains(room.Zone))
			return "This record lacks a verified date and place within this jurisdiction.";
		if (!Timely(policy, record, occurred, World)) return "The period for beginning proceedings has closed.";
		var registry = CivilRegistry.For(World);
		if (Duplicate(registry.All<DocumentaryCharge>(DocumentaryRegistry.ChargeKind), policy.ZoneId,
			    record.AccountKey, defendant, lawId))
			return "That person has already been charged under this law for this account.";
		if (RuntimeSideEffectContext.IsCrimeCreationSuppressed || !CommandExecutionScope.TryContinue())
			return "The charge was interrupted.";
		var charge = LoanService.GuardedTransaction(World, () =>
		{
			CommandExecutionScope.MarkCommitted();
			var crime = Crime.FileDocumentaryCharge(accused, actor, law, room, occurred, utc,
				$"Documentary receipt #{receipt.Number}, exhibit {index}. See CASEFILE SHOW {receipt.Number}.");
			var link = new DocumentaryCharge(policy.ZoneId, receipt.Number, crime.Id, lawId, defendant,
				Id, index, record.AccountKey, reason);
			registry.Put(policy.ZoneId, DocumentaryRegistry.ChargeKind, DocumentaryRegistry.Key(crime.Id), link);
			Save(receipt with { State = "Charged", CrimeId = crime.Id, ReviewedBy = Id, ReviewNote = reason },
				$"Charge #{crime.Id} · {law.Name}");
			return link;
		}, link =>
		{
			using var scope = FMDB.BeginIndependentScope(requireWrites: true);
			return registry.GetFresh<DocumentaryCharge>(policy.ZoneId, DocumentaryRegistry.ChargeKind,
				DocumentaryRegistry.Key(link.CrimeId)) == link;
		});
		return $"Charge #{charge.CrimeId} · {law.Name.ColourName()} · receipt #{receipt.Number}. The court will determine the case.";
	}

	private string Restitution(MunicipalJusticeComplaint receipt, StringStack args)
	{
		if (!Judge || DocumentaryRegistry.Interested(actor, receipt) || !MunicipalService.DocumentaryJudge(actor, policy, receipt) ||
		    receipt.CrimeId is not long crimeId || World.Crimes.Get(crimeId) is not { } crime ||
		    crime.Law.Id != policy.AdvanceLaw || DocumentaryRegistry.Charge(crime) is not { } link ||
		    link.Officer == Id || link.Defendant == Id || link.Receipt != receipt.Number)
			return "Only the independent bench may determine restitution on an embezzlement charge.";
		var record = receipt.Papers.Exhibits[link.Exhibit - 1].Record;
		var token = args.PopSpeech();
		var allowed = 0M;
		if (record.Source != "advance" || World.Shops.Get(record.ShopId) is not { } shop ||
		    shop.Currency.Id != record.CurrencyId || shop.EconomicZone.Id != policy.ZoneId ||
		    token != "0" && !shop.Currency.TryGetExactPrice(token, out allowed) || allowed < 0M || !Valid(args.SafeRemainingArgument))
			return "Give the amount of legitimate expenses (0 if none) and reasons for the order.";
		using (new FMDB())
		{
			var row = FMDB.Context.CommercialAdvances.AsNoTracking().SingleOrDefault(x => x.Id == record.RecordId);
			if (row is null || row.EmployeeId != crime.CriminalId || row.ShopId != record.ShopId || row.CurrencyId != record.CurrencyId)
				return BadRecord;
			var book = AdvanceBook.Load(row);
			var order = new RestitutionOrder(row.Id, shop.Id, shop.Currency.Id, allowed, Id, args.SafeRemainingArgument);
			var balance = order.Due(book.Amount, book.Returned);
			if (balance <= 0 || !shop.Currency.FindCoinsForAmount(balance, out var exact).Any() || !exact)
				return "There is no payable balance after crediting expenses and all sums returned.";
			return MunicipalService.RecordRestitution(actor, crime, receipt, order) +
				$" Current shortfall {shop.Currency.Describe(balance, CurrencyDescriptionPatternType.ShortDecimal).ColourValue()}.";
		}
	}
}
