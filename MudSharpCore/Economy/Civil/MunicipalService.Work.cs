#nullable enable
using MudSharp.Character.Name;
using MudSharp.Construction;
using MudSharp.Economy.Currency;
using MudSharp.Economy.Employment;
using MudSharp.Economy.Lending;
using MudSharp.Effects.Concrete;
using MudSharp.GameItems;
using MudSharp.TimeAndDate;

namespace MudSharp.Economy.Civil;

internal sealed partial record Municipality
{
	public string RunnerKey { get; init; } = "";
	public string CashierKey { get; init; } = "";
	public string[] ErrandStops { get; init; } = [];
	public decimal ErrandAmount { get; init; }
	public int ErrandLimit { get; init; }
	public Dictionary<string, MunicipalLine> Lines { get; init; } = [];
}

internal sealed record MunicipalLine(long AppointmentId, string Buyer, string Inspector, string Destination,
	MunicipalOffer[] Offers);

internal sealed record MunicipalOffer(string Name, long ShopId, long MerchandiseId, long PrototypeId,
	decimal Maximum, string Purpose);

internal sealed record MunicipalDelivery(long ZoneId, long CharacterId, string Period, string Key, string Stop,
	long Expires, bool Voluntary, bool Signed = false, bool Complete = false);

internal sealed record MunicipalOrder(long ZoneId, string Category, string Period, string Key, string Choice, long Author,
	string State, long ReservedFor = 0, long Until = 0, long ItemId = 0, decimal Paid = 0,
	string Explanation = "", long Verifier = 0, long Supplier = 0, long Retry = 0);

internal static partial class MunicipalService
{
	private const string ErrandKind = "MunicipalErrand";
	private const string OrderKind = "MunicipalOrder";

	internal const string WorkHelp = """
		municipal work take [volunteer] - carry a public docket for the clerk
		municipal work sign - have the recipient sign at the named stop
		municipal work finish - return the signed docket to the cashier
		municipal work order <line> <offer> - issue a funded order as the officer responsible
		municipal work award <line> <worker> - select a present worker as the officer responsible
		municipal work claim <line> - reserve the delivery for ten minutes
		municipal work deliver <line> <held item> - deliver your own goods to the named counter
		municipal work release <line> - relinquish an incomplete delivery
		municipal duty - see the other powers of your post
		""";

	private static string WorkPeriod(IFuturemud world, Municipality office) =>
		FinancePeriod(office, Date(world, office)).GetDateTimeString();

	private static string WorkMoney(IFuturemud world, Municipality office, decimal price) =>
		world.Currencies.Get(office.CurrencyId)?.Describe(price, CurrencyDescriptionPatternType.Short) ??
		throw new InvalidOperationException("The charter has no local currency.");

	private static MunicipalDelivery? CurrentErrand(ICharacter actor, Municipality office) =>
		CivilRegistry.For(actor.Gameworld).Get<MunicipalDelivery>(office.ZoneId, ErrandKind,
			CharacterInstanceIdentityComparer.IdentityId(actor).ToString(System.Globalization.CultureInfo.InvariantCulture));

	private static void SaveErrand(IFuturemud world, MunicipalDelivery delivery) =>
		CivilRegistry.For(world).Put(delivery.ZoneId, ErrandKind,
			delivery.CharacterId.ToString(System.Globalization.CultureInfo.InvariantCulture), delivery);

	internal static bool IssueDocket(IFuturemud world, Municipality office, MunicipalDelivery entry, out string error)
	{
		var failure = "The month’s paid turns are filled.";
		var identity = entry.CharacterId.ToString(System.Globalization.CultureInfo.InvariantCulture);
		var accepted = LoanService.GuardedTransaction(world, () =>
		{
			if (CivilRegistry.For(world).Get<MunicipalDelivery>(office.ZoneId, ErrandKind, identity) is
			    { Complete: false } previous && previous.Expires > Seconds(world, office))
			{
				failure = "An open docket is already registered.";
				return false;
			}
			if (!entry.Voluntary && (office.ErrandAmount <= 0 || office.ErrandLimit <= 0 ||
			    (FinanceBook(world, office)?.Reservations.Values.Count(x => x.Category == "errand" &&
				    x.Period == entry.Period && x.State is "Pending" or "Settled") ?? 0) >= office.ErrandLimit ||
			    !TryReserve(world, office, entry.Key, office.StaffIds[office.ClerkKey],
				    entry.CharacterId, office.ErrandAmount, out failure))) return false;
			SaveErrand(world, entry);
			return true;
		}, _ => CivilRegistry.For(world).GetFresh<MunicipalDelivery>(office.ZoneId, ErrandKind, identity)?.Key == entry.Key);
		error = accepted ? "" : failure;
		return accepted;
	}

	private static void Errand(ICharacter actor, Municipality office, string operation, bool volunteer)
	{
		var world = actor.Gameworld;
		var now = Seconds(world, office);
		var delivery = CurrentErrand(actor, office);
		var period = WorkPeriod(world, office);
		var sid = CharacterInstanceIdentityComparer.IdentityId(actor);
		var cashier = AtPost(world, office, office.CashierKey);
		var here = cashier is not null && actor.Location == cashier.Location && actor.RoomLayer == cashier.RoomLayer;
		var active = delivery is { Complete: false } && delivery.Expires > now;
		if (operation == "take")
		{
			if (!here)
			{
				actor.OutputHandler.Send("Ask the cashier at the public desk for an errand.");
				return;
			}

			if (active)
			{
				actor.OutputHandler.Send("Finish your current docket first. Use municipal work for its destination.");
				return;
			}

			if (delivery is { Voluntary: false, Complete: false } && delivery.Period == period)
				CancelReservation(world, office, delivery.Key, out _);

			var stop = office.ErrandStops.Where(x => AtPost(world, office, x) is { } npc &&
			                                        npc.Location != actor.Location && npc != cashier)
				.OrderBy(x => x, StringComparer.Ordinal).ToArray();
			if (stop.Length == 0)
			{
				actor.OutputHandler.Send("There is no officer ready to receive a docket just now.");
				return;
			}

			var day = Date(world, office).Date.GetRoundtripString();
			if (RecordFor(world, office, sid)?.Activities.GetValueOrDefault("delivery")?.Contains(day) == true)
			{
				actor.OutputHandler.Send("You have already finished a docket today. Try another trade or return tomorrow.");
				return;
			}

			var destination = stop[ActivityDays(world, office, sid, "delivery") % stop.Length];
			var key = $"errand:{Guid.NewGuid():N}";
			var error = "The month’s paid turns are filled.";
			var entry = new MunicipalDelivery(office.ZoneId, sid, period, key, destination, now + 1200, volunteer);
			if (!IssueDocket(world, office, entry, out error))
			{
				actor.OutputHandler.Send(error + " You can still take an unpaid turn with municipal work take volunteer.");
				return;
			}

			var fee = volunteer ? "an unpaid turn" : WorkMoney(world, office, office.ErrandAmount);
			actor.OutputHandler.Send($"The cashier offers {fee}. Take the duplicate to {AtPost(world, office, destination)!.Location.Name.ColourName()}, " +
				"use municipal work sign, then return here and use municipal work finish within twenty running minutes.");
			return;
		}

		if (delivery is null || !active)
		{
			actor.OutputHandler.Send("You have no outstanding docket. Use municipal work take at the public desk.");
			return;
		}

		if (operation == "sign")
		{
			var recipient = AtPost(world, office, delivery.Stop);
			if (recipient is null || recipient.Location != actor.Location || recipient.RoomLayer != actor.RoomLayer)
			{
				actor.OutputHandler.Send("Present the docket at the correct staffed counter.");
				return;
			}
			SaveErrand(world, delivery with { Signed = true });
			actor.OutputHandler.Send("The recipient signs your duplicate. Return to the cashier with municipal work finish.");
			return;
		}

		if (!here || !delivery.Signed)
		{
			actor.OutputHandler.Send("Return a signed docket at the public pay counter.");
			return;
		}

		var problem = "That docket has already changed.";
		if (!LoanService.GuardedTransaction(world, () =>
		    {
			    if (CurrentErrand(actor, office) != delivery || !delivery.Voluntary &&
			        !TrySettle(world, office, delivery.Key, cashier!.Id, out problem)) return false;
			    SaveErrand(world, delivery with { Complete = true });
			    Credit(actor, office, "delivery");
			    return true;
		    }, _ => CivilRegistry.For(world).GetFresh<MunicipalDelivery>(office.ZoneId, ErrandKind,
			    sid.ToString(System.Globalization.CultureInfo.InvariantCulture)) is { Complete: true } paid && paid.Key == delivery.Key))
		{
			actor.OutputHandler.Send(problem);
			return;
		}
		actor.OutputHandler.Send(delivery.Voluntary
			? "The cashier records your voluntary service."
			: "The cashier records your service and pay. Use municipal finance claim to collect it.");
	}

	private static MunicipalOrder? CurrentOrder(IFuturemud world, Municipality office, string line) =>
		CivilRegistry.For(world).Get<MunicipalOrder>(office.ZoneId, OrderKind, line);

	private static void SaveOrder(IFuturemud world, MunicipalOrder order) =>
		CivilRegistry.For(world).Put(order.ZoneId, OrderKind, order.Category, order);

	private static void WorkCommand(ICharacter actor, Municipality office, StringStack args)
	{
		var world = actor.Gameworld;
		var action = args.PopForSwitch();
		if (action is "take" or "sign" or "finish")
		{
			var option = args.PopForSwitch();
			if (!args.IsFinished || option != "" && (action != "take" || option != "volunteer"))
			{
				actor.OutputHandler.Send(WorkHelp);
				return;
			}
			Errand(actor, office, action, option == "volunteer");
			return;
		}

		if (action is "" or "list")
		{
			var sb = new StringBuilder();
			sb.AppendLine("Orders on the public roll".ColourName());
			foreach (var (category, line) in office.Lines)
			{
				var order = CurrentOrder(world, office, category);
				var site = world.Rooms.Get(office.Stations.GetValueOrDefault(line.Destination))?.Name;
				sb.AppendLine($"{category.ColourName()} at {site}. " + (order is null ? "Awaiting a choice." :
					$"{order.Choice}  {order.State}  {order.Explanation}"));
				foreach (var offer in line.Offers)
					sb.AppendLine($"  {offer.Name.ColourValue()}  {offer.Purpose}  {WorkMoney(world, office, offer.Maximum)} maximum.");
			}
			if (CurrentErrand(actor, office) is { Complete: false } docket && docket.Expires > Seconds(world, office))
			{
				var destination = world.Rooms.Get(office.Stations[docket.Stop]);
				sb.AppendLine(docket.Signed ? "Return to the cashier and use municipal work finish." :
					$"Take your duplicate to {destination?.Name} and use municipal work sign.");
			}
			else
			{
				sb.AppendLine($"A public errand pays {WorkMoney(world, office, office.ErrandAmount)} while funds last. Ask the cashier with municipal work take.");
			}
			sb.AppendLine(WorkHelp);
			actor.OutputHandler.Send(sb.ToString());
			return;
		}

		var name = args.PopForSwitch();
		if (!office.Lines.TryGetValue(name, out var job))
		{
			actor.OutputHandler.Send(WorkHelp);
			return;
		}
		HandleOrder(actor, office, name, job, action, args);
	}
}
