using Microsoft.EntityFrameworkCore;
using MudSharp.Character;
using MudSharp.Database;
using MudSharp.Economy.Advances;
using MudSharp.Economy.Currency;
using MudSharp.Economy.Employment;
using MudSharp.Economy.Lending;
using MudSharp.Economy.Payment;
using MudSharp.Economy.Shops;
using MudSharp.GameItems;
using MudSharp.TimeAndDate;
using ReceiptRow = MudSharp.Models.CommercialReceiptRecord;
using AdvanceRow = MudSharp.Models.CommercialAdvanceRecord;

#nullable enable

namespace MudSharp.Economy.Commerce;

internal sealed partial class CommercialBoard
{
	// The shop calls the payment callback before releasing stock. A durable paid checkpoint is essential:
	// if any transfer or item callback interrupts the sale, neither the agent nor a worker can buy again.
	internal sealed class PurchasePayment(CommercialBoard board, ICharacter actor, CommercialBook book, IShop supplier)
		: IShopCheckoutPayment, IFreshnessCheckout
	{
		public FreshnessRequirement? RequiredFreshness => book.Terms.Freshness;
		public ICurrency Currency => supplier.Currency;
		public bool PreservePurchasedItemIdentity => true;
		public string PaymentFailureMessage { get; private set; } = "The authorised expenditure has changed.";
		internal CommercialBook? Paid { get; private set; }
		internal TransactionRecord? Sale { get; set; }
		public decimal AccessibleMoneyForPayment() => Paid == null ? book.Terms.SpendingLimit : 0M;
		public decimal AccessibleMoneyForCredit() => 0M;
		public void GivePayment(decimal amount) => throw new InvalidOperationException("A commission cannot issue credit.");
		public void TakePayment(decimal amount)
		{
			if (!TryTakePayment(amount)) throw new CommercialRefusal(PaymentFailureMessage);
		}

		public bool TryTakePayment(decimal price)
		{
			if (Paid != null || price <= 0M || price > book.Terms.SpendingLimit || price > book.Terms.TotalLimit) return false;
			try
			{
				board.PurchaseAuthority(actor, book);
				Paid = board.Post(actor, p =>
				{
					var now = board.Clock(book.Terms);
					var account = book.Terms.Funding == CommercialFunding.Account;
					if (!account) Tender(actor, Currency, price);
					else if (book.Escrow < price) throw new CommercialRefusal("There is too little in reserve.");
					VirtualCashLedger.CreditBankOrVirtual(supplier, Currency, price, actor,
						account ? board.Principal(book.Terms) : actor, "CommissionPurchase",
						$"Commission #{book.Id}", supplier.BankAccount, now.Date, supplier, book.Reference);
					return p.Save(book with { Status = CommercialStatus.Purchasing, Expense = price,
							Escrow = account ? book.Escrow - price : book.Escrow },
						"Supplier paid", $"Awaiting handover from shop #{supplier.Id} for {price}.", now.Now);
				});
				return true;
			}
			catch (CommercialRefusal refusal)
			{
				PaymentFailureMessage = refusal.Message;
				return false;
			}
		}
	}

	private IMerchandise PurchaseAuthority(ICharacter actor, CommercialBook b)
	{
		var t = b.Terms;
		if (b.Standing || b.AgentId != Identity(actor) || b.Status != CommercialStatus.Accepted ||
		    b.Work != CommercialWork.Purchase || b.Expense != 0M || b.ReceiptId.HasValue ||
		    b.Revision != Find(b.Id)?.Revision || Clock(t).Now >= b.Deadline)
			throw new CommercialRefusal("There is no unspent purchase authority for you on that commission.");
		RequireEligible(actor, t, false);
		if (Goods(t) is not { Shop: IPermanentShop supplier, WillSell: true } line ||
		    !supplier.ShopfrontRooms.Contains(actor.Location) || !supplier.IsTrading ||
		    supplier.IsManager(actor) || supplier.IsProprietor(actor) ||
		    t.PrincipalType == CommercialPrincipal.Shop && t.PrincipalId == supplier.Id)
			throw new CommercialRefusal("Visit the named supplier during trading hours. You cannot supply your own commission.");
		if (t.WarrantId is { } warrant && !actor.Body.ExternalItems.Any(x => x.Id == warrant))
			throw new CommercialRefusal("Carry the specified letter of authority.");
		if (b.TaskId.HasValue) RequireTask(b, true);
		if (t.Funding == CommercialFunding.Advance && !OpenAdvance(b))
			throw new CommercialRefusal("Draw and collect the authorised advance first.");
		return line;
	}

	internal static List<IGameItem> PurchaseStock(IMerchandise line, FreshnessRequirement? required = null) =>
		line.Shop.StockedItems(line)
			.Where(x => (required is null && line.FreshnessPolicy?.Sale is null || Shops.Shop.CanReleaseStock(x)) &&
			            !Encumbered(x) && Clean(x, retailSource: true) && PublicSupply.Whole(x) &&
			            line.IsMerchandiseFor(x, true))
			.OrderBy(x => x.Id)
			.Rotate(FreshnessRequirement.Combine(line.FreshnessPolicy?.Sale, required))
			.ToList();

	internal string Buy(ICharacter actor, CommercialBook b)
	{
		var line = PurchaseAuthority(actor, b);
		var supplier = line.Shop;
		var t = b.Terms;
		var method = new PurchasePayment(this, actor, b, supplier);
		var stock = PurchaseStock(line, t.Freshness);
		if (stock.Count == 0) throw new CommercialRefusal("The supplier has none of the specified goods in stock.");
		var can = t.ByWeight
			? supplier.CanBuyCommodityWeight(actor, line, t.Quantity, method, stock)
			: supplier.CanBuyExact(actor, line, (int)t.Quantity, method, stock);
		if (!can.Truth) return $"You cannot make that purchase because {can.Reason}.";
		var items = (t.ByWeight
			? supplier.BuyCommodityWeight(actor, line, t.Quantity, method, stock)
			: supplier.BuyExact(actor, line, (int)t.Quantity, method, stock)).ToArray();
		if (method.Paid is not { } paid) return method.PaymentFailureMessage;
		_world.SaveManager.Flush();
		if (items.Length == 0 || method.Sale is not { Id: > 0 } sale || !Matches(t, items, t.Quantity, checkFreshness: false) ||
		    items.Any(x => !x.IsOwnedBy(actor) || InCustody(x)))
		{
			Flag(paid, actor, "Supplier was paid but the lot could not be verified.", CommercialStatus.Recovery);
			return "The purchase needs reconciliation. Do not pay again.";
		}

		return AttachReceipt(actor, paid, sale.Id, items);
	}

	// A supplier can already be holding an identical commodity. A matching purchase
	// for an accepted supply job stays a separate, personally owned lot.
	internal static bool SeparateSupplyLot(ICharacter actor, IMerchandise line, IReadOnlyCollection<IGameItem> items)
	{
		if (actor.Gameworld is not { } world || !Boards.TryGetValue(world, out var board)) return false;
		var id = Identity(actor);
		return board.Live.Any(x => !x.Standing && x.Status == CommercialStatus.Accepted &&
			(x.Work == CommercialWork.Supply && x.AgentId == id ||
			 x.Work == CommercialWork.Brokerage && x.SupplierCharacterId == id) &&
			x.Terms.SupplierId == line.Shop.Id && x.Terms.MerchandiseId == line.Id &&
			board.Matches(x.Terms, items, x.Terms.Quantity));
	}

	// A normal cash sale can also be submitted, but only if this exact purchase was witnessed after acceptance.
	internal static CommercialBook? Witness(ICharacter actor, IMerchandise line, IPaymentMethod method,
		IReadOnlyCollection<IGameItem> items)
	{
		if (method is not ShopCashPayment || actor.Gameworld is not { } world || !Boards.TryGetValue(world, out var board) ||
		    LoanService.GuardingSettlement) return null;
		return board.Live.FirstOrDefault(x => x.AgentId == Identity(actor) && !x.Standing &&
			x.Status == CommercialStatus.Accepted && x.Work == CommercialWork.Purchase &&
			x.Terms.Funding is CommercialFunding.Reimbursement or CommercialFunding.Advance &&
			x.Terms.WarrantId == null && x.Terms.MerchandiseId == line.Id && x.Terms.SupplierId == line.Shop.Id &&
			board.Matches(x.Terms, items, x.Terms.Quantity));
	}

	internal static void Witnessed(ICharacter actor, CommercialBook b, TransactionRecord sale,
		IReadOnlyCollection<IGameItem> items)
	{
		var board = For(actor.Gameworld);
		try
		{
			board.PurchaseAuthority(actor, b);
			if (sale.PretaxValue + sale.Tax > b.Terms.SpendingLimit || items.Any(x => x.Deleted || !x.IsOwnedBy(actor)))
				return;
			actor.Gameworld.SaveManager.Flush();
			board.Change(b with { EvidenceSale = sale.Id, EvidenceItems = items.Select(x => x.Id).ToArray() },
				actor, "Cash slip", $"Sale #{sale.Id}, items {string.Join(", ", items.Select(x => x.Id))}.");
			actor.OutputHandler.Send($"Submit this purchase with {($"commission receipt {b.Id} {sale.Id}").ColourCommand()} before delivery.");
		}
		catch (Exception ex) when (ex is CommercialRefusal || LoanService.IsDatabaseFailure(ex))
		{
			actor.OutputHandler.Send("The cash purchase stands, but the commission clerk could not verify that slip.");
		}
	}

	internal string Receipt(ICharacter actor, CommercialBook b, long saleId)
	{
		if (b.AgentId != Identity(actor) || b.Terms.Funding == CommercialFunding.Account || b.EvidenceSale != saleId ||
		    b.Status != CommercialStatus.Accepted || b.ReceiptId.HasValue || Clock(b.Terms).Now >= b.Deadline ||
		    b.Terms.Funding == CommercialFunding.Advance && !OpenAdvance(b))
			throw new CommercialRefusal("Submit a witnessed cash purchase made for this commission before it expires.");
		if (b.TaskId.HasValue) RequireTask(b, true);
		var items = b.EvidenceItems.Select(x => _world.Items.Get(x)!).ToArray();
		if (items.Any(x => x == null || x.InInventoryOf != actor.Body || !x.IsOwnedBy(actor) || InCustody(x)) ||
		    !Matches(b.Terms, items, b.Terms.Quantity, checkFreshness: false))
			throw new CommercialRefusal("Bring the exact goods on that slip, intact and in your possession.");
		return AttachReceipt(actor, b, saleId, items);
	}

	private string AttachReceipt(ICharacter actor, CommercialBook b, long saleId, IGameItem[] items)
	{
		var t = b.Terms;
		var owner = Principal(t);
		var result = Post(actor, p =>
		{
			using var context = new FMDB();
			var db = FMDB.Context;
			var sale = db.ShopTransactionRecords.AsNoTracking().SingleOrDefault(x => x.Id == saleId);
			if (sale == null || sale.TransactionType != (int)ShopTransactionType.Sale || sale.ThirdPartyId != b.AgentId ||
			    sale.CurrencyId != t.CurrencyId || sale.ShopId != t.SupplierId || sale.MerchandiseId != t.MerchandiseId ||
			    sale.PretaxValue + sale.Tax <= 0M || sale.PretaxValue + sale.Tax > t.SpendingLimit ||
			    b.Expense > 0M && b.Expense != sale.PretaxValue + sale.Tax ||
			    db.CommercialReceipts.Any(x => x.SaleId == saleId) ||
			    db.CommercialCounterfoils.Any(x => x.SaleId == saleId && x.AdvanceId != b.AdvanceId))
				throw new CommercialRefusal("That sale is already accounted for or outside your authority.");

			var ids = items.Select(x => x.Id).ToArray();
			var amount = sale.PretaxValue + sale.Tax;
			db.CommercialReceipts.Add(new ReceiptRow { SaleId = saleId, SupplierId = sale.ShopId,
				CharacterId = Identity(actor), ContractId = b.Id, CurrencyId = t.CurrencyId, Total = amount,
				Items = CommercialDocument.Encode(ids) });
			foreach (var item in items)
			{
				LoanService.OnRollback(() => { if (!item.Deleted && item.IsOwnedBy(owner)) item.SetOwner(actor); });
				item.SetOwner(owner);
			}

			return p.Save(b with { Items = ids, ReceiptId = saleId, Expense = amount,
				Status = CommercialStatus.InCustody, EvidenceItems = [], EvidenceSale = null },
				"Custody", $"Purchased on sale #{saleId} for {amount}.", Clock(t).Now);
		});
		var slip = result.AdvanceId is { } advance
			? $" Account for it with {($"advance receipt {advance} {saleId}").ColourCommand()}." : "";
		return $"Sale #{saleId} recorded. You hold the principal's goods for commission #{b.Id}.{slip}";
	}

	private static bool OpenAdvance(CommercialBook b)
	{
		using (new FMDB())
			return b.AdvanceId is { } id && FMDB.Context.CommercialAdvances.AsNoTracking().SingleOrDefault(x =>
				x.Id == id && x.EmployeeId == b.AgentId && x.ShopId == b.Terms.PrincipalId &&
				x.CurrencyId == b.Terms.CurrencyId && !x.Closed) is { } row && AdvanceBook.Load(row).Editable;
	}

	internal string Draw(ICharacter actor, CommercialBook b)
	{
		var t = b.Terms;
		if (b.AgentId != Identity(actor) || b.Work != CommercialWork.Purchase || b.Status != CommercialStatus.Accepted ||
		    t.Funding != CommercialFunding.Advance || b.AdvanceId.HasValue || Clock(t).Now >= b.Deadline ||
		    Principal(t) is not IPermanentShop shop || !shop.ShopfrontRooms.Contains(actor.Location) || !shop.IsEmployee(actor))
			throw new CommercialRefusal("Draw your authorised employee advance at the issuing shop.");
		var advanced = Post(actor, p =>
		{
			using var context = new FMDB();
			var db = FMDB.Context;
			var policy = db.CommercialAdvancePolicies.Find(shop.Id);
			if (policy == null || policy.CurrencyId != t.CurrencyId || !policy.Standing || policy.Limit < t.SpendingLimit ||
			    db.CommercialAdvances.Any(x => x.ShopId == shop.Id && x.EmployeeId == b.AgentId && !x.Closed))
				throw new CommercialRefusal("The standing advance policy or an open account prevents a new drawing.");
			var now = Clock(t);
			var row = new AdvanceRow { ShopId = shop.Id, EmployeeId = Identity(actor),
				CurrencyId = t.CurrencyId, AuditTraitId = policy.AuditTraitId };
			var advance = new AdvanceBook { Employee = actor.PersonalName.GetName(Character.Name.NameStyle.FullName),
				Purpose = $"Commission #{b.Id}", Amount = t.SpendingLimit, Author = 0,
				Due = (now.Date + MudTimeSpan.FromDays(7)).GetDateTimeString() };
			advance.Journal.Add(new(Identity(actor), now.Date.GetDateTimeString(), "Standing request", advance.Purpose));
			advance.Save(row);
			db.Add(row);
			db.SaveChanges();
			return p.Save(b with { AdvanceId = row.Id }, "Advance requested", $"Advance #{row.Id}.", now.Now);
		});
		return $"Advance #{advanced.AdvanceId} linked. " +
		       new AdvanceDesk(actor, shop).Run(new StringStack($"collect {advanced.AdvanceId}"));
	}
}
