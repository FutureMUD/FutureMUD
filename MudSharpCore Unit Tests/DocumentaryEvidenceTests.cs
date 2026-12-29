#nullable enable

using System;
using System.Linq;
using System.Text.Json;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Character;
using MudSharp.Economy;
using MudSharp.Economy.Advances;
using MudSharp.Economy.Civil;
using MudSharp.Economy.Currency;
using MudSharp.Economy.Returns;
using MudSharp.Effects.Concrete;
using MudSharp.Framework;
using MudSharp.RPG.Law;
using MudSharp.TimeAndDate;
using MudSharp.TimeAndDate.Date;
using Db = MudSharp.Models;

namespace MudSharp_Unit_Tests;

[TestClass]
public class DocumentaryEvidenceTests
{
	private const long AdvanceLaw = 101;
	private const long TaxLaw = 102;

	private static DocumentaryPolicy Policy => new(2, 1, 11, 12, AdvanceLaw, TaxLaw)
	{
		AdvanceShops = [10], ReturnShops = [5, 10], RelatedLaws = [50]
	};

	private static DocumentaryAct Author(long id) => new(id, $"Person {id}", "Filed", null, 20,
		"date", new DateTime(2025, 7, 1, 0, 0, 0, DateTimeKind.Utc));

	private static DocumentaryRecord Claim(string source = "advance") =>
		new(source, 17, 1, 10, 1, "Stationery", Author(3), ["Declared"], [970], [Author(3)], [18]);

	private static DocumentaryCharge Charge => new(2, 32, 7, AdvanceLaw, 3, 21, 1, "advance/17", "Report");

	[TestMethod]
	public void Statement_ProjectsOnlyTheSelectedSubmission()
	{
		var book = new AdvanceBook();
		book.Journal.Add(new(3, "date", "Changed", "secret", new(34, "private"), 1, true));
		book.Journal.Add(new(3, "date", "Statement", "", new(40, "paper"), 1));
		book.Journal.Add(new(3, "date", "Submitted", ""));
		book.Journal.Add(new(3, "date", "Statement", "", new(34, "paper"), 1));
		book.Journal.Add(new(3, "date", "Statement", "", new(6, "porter"), 2));
		book.Journal.Add(new(3, "date", "Submitted", ""));
		book.Journal.Add(new(3, "date", "Statement", "", new(11, "draft"), 1));
		Assert.AreEqual(40M, CommercialEvidence.SubmittedLines(book, 1).Single().Version!.Amount);
		CollectionAssert.AreEqual(new[] { "paper", "porter" },
			CommercialEvidence.SubmittedLines(book, 2).Select(x => x.Version!.Details).ToArray());
		Assert.AreEqual(0, CommercialEvidence.SubmittedLines(book, 3).Length);
	}

	[TestMethod]
	public void WithdrawnSlip_VerificationOfADraftCannotCorroborateEarlierSubmission()
	{
		var book = new AdvanceBook();
		var original = new Expense(34, "paper", 970, 5);
		var draft = original with { Removed = true, Concealment = 40 };
		book.Journal.Add(new(3, "date", "Statement", "", original, 1));
		book.Journal.Add(new(3, "date", "Submitted", ""));
		book.Journal.Add(new(8, "date", "Query", "Explain"));
		book.Journal.Add(new(8, "date", "Discovered", "", draft, 1));
		book.Journal.Add(new(8, "date", "Verified", "draft", draft, 1));
		Assert.IsNull(CommercialEvidence.VerifiedLine(book, 1, 1));
		book.Journal.Add(new(3, "date", "Statement", "", draft, 1, Private: true));
		book.Journal.Add(new(3, "date", "Submitted", ""));
		Assert.IsNull(CommercialEvidence.VerifiedLine(book, 2, 1));
		book.Journal.Add(new(8, "date", "Verified", "after submission", draft, 1));
		Assert.AreEqual("after submission", CommercialEvidence.VerifiedLine(book, 2, 1)?.Note);
		Assert.AreEqual(0, CommercialEvidence.SubmittedLines(book, 2).Length);
		Assert.IsNull(CommercialEvidence.VerifiedLine(book, 1, 1));
	}

	[TestMethod]
	public void Return_RequiresLodgementAndPreservesSeparateSignaturesWithoutPrivateHistory()
	{
		var currency = new Mock<ICurrency>();
		currency.Setup(x => x.Describe(It.IsAny<decimal>(), CurrencyDescriptionPatternType.ShortDecimal))
			.Returns((decimal amount, CurrencyDescriptionPatternType _) => amount.ToString());
		var shop = Mock.Of<IShop>(x => x.Id == 10 && x.Currency == currency.Object);
		var row = new Db.SalesTaxReturn { Id = 17, CurrencyId = 1 };
		var book = new ReturnBook
		{
			Books = [new(970, "undisclosed inventory", 32M, 2M, true, false)],
			End = "period close", ReviewUntil = "later", Concealment = { [970] = 74 }
		};
		var request = new DocumentaryRequest("return", 17, 1);
		Assert.IsNull(CommercialEvidence.Declaration(shop, row, book, request));
		TaxNote Signed(long id) => new(id, $"Signer {id}", "date", "Signed", "", Act: Author(id));
		var first = new TaxSchedule { Prepared = Signed(4), Omitted = [970] };
		book.Filings.Add(new(first, Signed(5), Signed(6)));
		book.Journal.Add(new(4, "private", "date", "Inspected", "hidden", true, Act: Author(4), Version: 1));
		var copy = CommercialEvidence.Declaration(shop, row, book, request)!;
		Assert.AreEqual(0M, copy.Amount);
		Assert.AreEqual("period close", copy.PeriodEnd);
		Assert.AreEqual(0, copy.SaleIds.Length);
		Assert.AreEqual(6L, copy.Act.CharacterId);
		CollectionAssert.AreEqual(new long[] { 4, 5, 6 }, copy.Participants.Select(x => x.CharacterId).ToArray());
		Assert.IsNull(CommercialEvidence.Declaration(shop, row, book, new("inspection", 17)));
		var text = JsonSerializer.Serialize(copy);
		foreach (var word in new[] { "undisclosed inventory", "hidden", "970", "Concealment", "Omitted" })
			Assert.IsFalse(text.Contains(word, StringComparison.Ordinal), word);
		book.Filings.Add(new(new TaxSchedule(), Signed(5), Signed(6)));
		Assert.AreEqual(2M, CommercialEvidence.Declaration(shop, row, book, request with { Version = 2 })!.Amount);
		Assert.AreEqual(text, JsonSerializer.Serialize(CommercialEvidence.Declaration(shop, row, book, request)));
		foreach (var id in new long[] { 4, 5, 6 })
			Assert.IsTrue(DocumentaryDesk.MayCharge(Policy, copy, id, TaxLaw, CrimeTypes.TaxEvasion));
		Assert.IsFalse(DocumentaryDesk.MayCharge(Policy, copy, 12, TaxLaw, CrimeTypes.TaxEvasion));
		Assert.IsFalse(DocumentaryDesk.MayCharge(Policy, copy with { Act = Author(0) }, 4, TaxLaw, CrimeTypes.TaxEvasion));
	}

	[TestMethod]
	public void Charge_RestrictsLawSubjectAndScopeAndRetainsIdentityAcrossReceipts()
	{
		var claim = Claim();
		Assert.IsTrue(DocumentaryDesk.MayCharge(Policy, claim, 3, AdvanceLaw, CrimeTypes.Embezzlement));
		Assert.IsFalse(DocumentaryDesk.MayCharge(Policy, claim, 18, AdvanceLaw, CrimeTypes.Embezzlement));
		Assert.IsFalse(DocumentaryDesk.MayCharge(Policy, claim, 3, TaxLaw, CrimeTypes.TaxEvasion));
		Assert.IsFalse(DocumentaryDesk.MayCharge(Policy, claim with { ShopId = 5 }, 3, AdvanceLaw, CrimeTypes.Embezzlement));
		Assert.IsFalse(DocumentaryDesk.MayCharge(Policy, claim, 3, 10, CrimeTypes.Fraud));
		Assert.IsTrue(DocumentaryDesk.MayCharge(Policy, claim, 12, 50, CrimeTypes.Bribery));
		Assert.IsFalse(DocumentaryDesk.MayCharge(Policy, claim, 12, 50, CrimeTypes.Murder));
		Assert.IsTrue(DocumentaryDesk.Duplicate([Charge], 2, claim.AccountKey, 3, AdvanceLaw));
		Assert.IsFalse(DocumentaryDesk.Duplicate([Charge], 2, claim.AccountKey, 4, AdvanceLaw));
		Assert.IsFalse(DocumentaryDesk.Duplicate([Charge], 2, claim.AccountKey, 3, 50));
		Assert.IsFalse(DocumentaryDesk.Duplicate([Charge], 2, Claim("return").AccountKey, 3, AdvanceLaw));
	}

	[TestMethod]
	public void Proof_CopiesAndUnrelatedChecksCannotSupplyCorroboration()
	{
		var claim = Claim();
		var verification = claim with { Source = "verification", Act = Author(12), Independent = true };
		bool Supports(DocumentaryRecord record) => new DocumentaryPapers
		{
			Exhibits = [new(claim, Author(18)), new(record, Author(19))]
		}.Supports(Charge);
		Assert.IsFalse(Supports(claim));
		Assert.IsFalse(Supports(verification with { Version = 2 }));
		Assert.IsFalse(Supports(verification with { RecordId = 18 }));
		Assert.IsFalse(Supports(verification with { SaleIds = [971] }));
		Assert.IsFalse(Supports(verification with { Act = Author(3) }));
		Assert.IsTrue(Supports(verification));
		var till = verification with { Source = "till", Version = 0, SaleIds = [] };
		Assert.IsFalse(Supports(till));
		Assert.IsTrue(new DocumentaryPapers
		{
			Exhibits = [new(claim with { Version = 0 }, Author(18)), new(till, Author(12))]
		}.Supports(Charge));
		var statement = Claim("return") with { Line = 970 };
		var inspection = statement with { Source = "inspection", Act = Author(12), Independent = true };
		var link = Charge with { LawId = TaxLaw, Account = statement.AccountKey };
		bool TaxSupport(DocumentaryRecord check) => new DocumentaryPapers
		{
			Exhibits = [new(statement, Author(12)), new(check, Author(12))]
		}.Supports(link);
		Assert.IsTrue(TaxSupport(inspection));
		Assert.IsFalse(TaxSupport(inspection with { SaleIds = [971] }));
		Assert.IsFalse(TaxSupport(inspection with { Version = 2 }));
	}

	[TestMethod]
	public void Repayment_OnlyARealShortfallCanBeRecoveredOnce()
	{
		var order = new RestitutionOrder(17, 10, 1, 34, 19, "Supplier confirms the invoice");
		Assert.AreEqual(6M, order.Due(48, 8));
		Assert.AreEqual(4M, order.Due(48, 10));
		Assert.AreEqual(0M, order.Due(48, 14));
		Assert.AreEqual(0M, order.Due(48, 20));
		var book = new AdvanceBook { State = "Accepted", Amount = 48, Returned = 8 };
		Assert.IsTrue(book.CanRepay(2, false));
		Assert.IsFalse(book.CanRepay(0, true));
		Assert.IsFalse(book.CanRepay(41, true));
		book.State = "Submitted";
		Assert.IsFalse(book.CanRepay(1, false));
		Assert.IsTrue(book.CanRepay(1, true));
		book.State = "Restored";
		Assert.IsFalse(book.CanRepay(1, true));
	}

	[TestMethod]
	public void EvidenceRequests_PreserveVersionAndSelectedLine()
	{
		Assert.IsTrue(DocumentaryDesk.ReadRequest(new StringStack("return 12 2 970"), out var selection));
		Assert.AreEqual(new DocumentaryRequest("return", 12, 2, 970), selection);
		Assert.IsTrue(DocumentaryDesk.ReadRequest(new StringStack("verification 17 3 1"), out selection));
		Assert.AreEqual(new DocumentaryRequest("verification", 17, 1, 3), selection);
		Assert.IsTrue(DocumentaryDesk.ReadRequest(new StringStack("till 17"), out selection));
		foreach (var invalid in new[] { "", "staff 17", "return 0", "inspection -1", "comparison 12", "till 17 2" })
			Assert.IsFalse(DocumentaryDesk.ReadRequest(new StringStack(invalid), out _), invalid);
	}

	[TestMethod]
	public void Limitation_UsesTheOriginalCalendarAndDoesNotRestartWithAnAmendmentOrComparison()
	{
		var (world, start) = MunicipalFinanceTests.CalendarFixture();
		var commercial = new Calendar(2, world);
		commercial.SetNoSave(true);
		commercial.SetupTestData();
		commercial.FeedClock = start.Clock;
		commercial.SetDate("1/jan/2027");
		var advance = Claim() with { FirstStatement = start.GetDateTimeString() };
		Assert.IsTrue(DocumentaryDesk.Timely(Policy, advance, start, world));
		Assert.IsTrue(DocumentaryDesk.Timely(Policy, advance with { Source = "verification" },
			commercial.CurrentDateTime, world));
		var period = Claim("return") with { PeriodEnd = start.GetDateTimeString() };
		Assert.IsTrue(DocumentaryDesk.Timely(Policy, period, start, world));
		var fiscal = (Calendar)world.Calendars.Get(1)!;
		fiscal.SetDate("1/jul/2026");
		Assert.IsFalse(DocumentaryDesk.Timely(Policy, period with { Version = 2 }, fiscal.CurrentDateTime, world));
		fiscal.SetDate("31/dec/2027");
		Assert.IsTrue(DocumentaryDesk.Timely(Policy, advance, fiscal.CurrentDateTime, world));
		fiscal.SetDate("1/jan/2028");
		Assert.IsFalse(DocumentaryDesk.Timely(Policy, advance with { Version = 4 }, fiscal.CurrentDateTime, world));
		Assert.IsFalse(DocumentaryDesk.Timely(Policy, advance with { Source = "verification" },
			commercial.CurrentDateTime, world));
	}

	[TestMethod]
	public void NativeHearing_RequiresHumanJudgeWithNoInterestAndIndependentCorroboration()
	{
		var (world, crime, defendant) = NativeFile();
		ICharacter Judge(long id, bool human = true) =>
			Mock.Of<ICharacter>(x => x.Gameworld == world && x.Id == id && x.IsPlayerCharacter == human);
		var judge = Judge(9);
		Assert.IsTrue(DocumentaryRegistry.ManualOnly(crime));
		Assert.IsFalse(DocumentaryRegistry.NativeDecision(judge, crime, true, out var refusal));
		StringAssert.Contains(refusal, "corroboration");
		Assert.IsTrue(DocumentaryRegistry.NativeDecision(judge, crime, false, out _));
		var receipt = DocumentaryRegistry.File(crime)!;
		var check = Claim("verification") with { Act = Author(22), Independent = true };
		DocumentaryRegistry.Save(world, receipt with
		{
			Papers = receipt.Papers with { Exhibits = [.. receipt.Papers.Exhibits, new(check, Author(20))] }
		});
		Assert.IsTrue(DocumentaryRegistry.NativeDecision(judge, crime, true, out _));
		foreach (var person in new[] { Judge(18), Judge(20), Judge(21), Judge(22), Judge(3), Judge(23, false) })
			Assert.IsFalse(DocumentaryRegistry.NativeDecision(person, crime, true, out _), person.Id.ToString());
		var hearing = new OnTrial(defendant.Object, crime.LegalAuthority, DateTime.UtcNow, [crime], manualTrial: true)
		{
			Defender = Judge(25), Prosecutor = Judge(26)
		};
		defendant.Setup(x => x.EffectsOfType<OnTrial>(null)).Returns([hearing]);
		Assert.IsTrue(MunicipalService.DocumentaryRepresentative(Judge(25), crime));
		Assert.IsTrue(MunicipalService.DocumentaryRepresentative(Judge(26), crime));
		Assert.IsFalse(MunicipalService.DocumentaryRepresentative(Judge(27), crime));
		Assert.IsFalse(DocumentaryRegistry.NativeDecision(Judge(25), crime, true, out _));
	}

	private static (IFuturemud, ICrime, Mock<ICharacter>) NativeFile()
	{
		var world = new Mock<IFuturemud>();
		world.SetupGet(x => x.Shops).Returns(new All<IShop>());
		var court = Mock.Of<ILegalAuthority>(x => x.Id == 1 && x.Gameworld == world.Object);
		var defendant = new Mock<ICharacter>();
		defendant.SetupGet(x => x.Id).Returns(3);
		defendant.SetupGet(x => x.Gameworld).Returns(world.Object);
		var law = Mock.Of<ILaw>(x => x.Gameworld == world.Object && x.Authority == court && x.Id == AdvanceLaw &&
			x.CrimeType == CrimeTypes.Embezzlement);
		var crime = Mock.Of<ICrime>(x => x.Id == 7 && x.Law == law && x.Gameworld == world.Object &&
			x.LegalAuthority == court && x.CriminalId == 3 && x.Criminal == defendant.Object && x.AccuserId == 21);
		Mock.Get(crime).SetupGet(x => x.WitnessMemories).Returns([]);
		var registry = CivilRegistry.For(world.Object);
		registry.Put(2, DocumentaryRegistry.OfficeKind, DocumentaryRegistry.OfficeKey, Policy);
		registry.Put(2, DocumentaryRegistry.ChargeKind, "7", Charge);
		DocumentaryRegistry.Save(world.Object, new MunicipalJusticeComplaint
		{
			Number = 32, ZoneId = 2, CrimeId = 7, ReporterId = 20,
			Papers = new() { Exhibits = [new(Claim(), Author(20))] }
		});
		return (world.Object, crime, defendant);
	}
}
