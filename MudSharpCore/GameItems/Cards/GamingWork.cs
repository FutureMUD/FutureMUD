#nullable enable

using System.Data;
using Microsoft.EntityFrameworkCore;
using MudSharp.Database;
using MudSharp.Economy;
using MudSharp.Economy.Currency;
using MudSharp.Economy.Employment;
using MudSharp.Models;
using MudSharp.NPC.AI;

namespace MudSharp.GameItems.Cards;

/// <summary>Both forms of employment grant the same work. A trial is neither a Job nor a contract.</summary>
internal readonly record struct GamingDuty(long? JobId, long? ContractId)
{
	internal static GamingDuty? For(ICharacter actor, GamingVenue venue, IShop shop, bool lesson)
	{
		var id = GameLedger.Identity(actor);
		if (id <= 0 || venue.ShopId != shop.Id)
		{
			return null;
		}

		if (actor.IsPlayerCharacter)
		{
			if (lesson)
			{
				return new GamingDuty(null, null);
			}

			var jobs = actor.ActiveJobs
				.Where(x => x.Listing.Id == venue.JobListingId && JobCurrent(x) && GameLedger.Identity(x.Character) == id)
				.Take(2).ToList();
			return jobs.Count == 1 ? new GamingDuty(jobs[0].Id, null) : null;
		}

		var now = EmploymentClock.CurrentInstant(shop);
		var contract = shop.ActiveEmploymentContracts()
			.FirstOrDefault(x => x.Employee.Id == id && OnDuty(x, now));
		return contract is null ? null : new GamingDuty(null, contract.Id);
	}

	internal static bool JobCurrent(IActiveJob job) =>
		!job.IsJobComplete && !job.Listing.IsArchived &&
		(job.JobDueToEnd is null || job.JobDueToEnd > job.Listing.EconomicZone.FinancialPeriodReferenceCalendar.CurrentDateTime);

	internal static bool StillEmployed(IFuturemud world, GamingVenue venue, GamingBooking work)
	{
		if (work.JobId is { } id)
		{
			return venue.JobListingId is { } listing &&
			       world.JobListings.Get(listing)?.ActiveJobs.Any(x => x.Id == id && JobCurrent(x)) == true;
		}

		if (work.ContractId is not { } contract) return work.Lesson;
		return world.Shops.Get(work.ShopId) is { } shop &&
		       shop.ActiveEmploymentContracts().Any(x => x.Id == contract && x.Employee.Id == work.HostId &&
			       OnDuty(x, EmploymentClock.CurrentInstant(shop)));
	}

	internal static bool OnDuty(IEmploymentContract contract, DateTimeOffset now) =>
		contract.Status == EmploymentStatus.Active && contract.StartedAt <= now &&
		(contract.EndsAt is null || now < contract.EndsAt) &&
		contract.Schedule.ScheduledDurationWithin(now, now.AddSeconds(1)) > TimeSpan.Zero;
}

internal static partial class GamingWork
{
	internal static string FeesForListing(IFuturemud world, long listing)
	{
		if (listing <= 0 || string.IsNullOrWhiteSpace(FMDB.ConnectionString)) return string.Empty;
		using (new FMDB())
		{
			var terms = FMDB.Context.GamingVenues.AsNoTracking()
				.Where(x => x.Enabled && x.JobListingId == listing && x.ShopId != null && x.Fee > 0 &&
				            x.Tables.Any(t => t.Service != GameVenues.Lesson))
				.Select(x => new { x.ShopId, x.Fee, x.Name })
				.ToList();
			return terms.Select(x => world.Shops.Get(x.ShopId!.Value)?.Currency is { } currency
					? $"{currency.Describe(x.Fee, CurrencyDescriptionPatternType.ShortDecimal).ColourValue()} per completed booking at {x.Name.ColourName()}"
					: null)
				.OfType<string>()
				.ListToString();
		}
	}

	internal static GamingBooking? AtTable(long surface)
	{
		using (new FMDB())
		{
			return FMDB.Context.GamingBookings.AsNoTracking()
				.FirstOrDefault(x => x.SurfaceId == surface && x.ActiveHostId != null);
		}
	}

	internal static GamingBooking? Active(ICharacter actor)
	{
		var id = GameLedger.Identity(actor);
		using (new FMDB())
		{
			return FMDB.Context.GamingBookings.AsNoTracking().SingleOrDefault(x => x.ActiveHostId == id);
		}
	}

	internal static bool Qualified(ICharacter actor, long venue)
	{
		var id = GameLedger.Identity(actor);
		using (new FMDB())
		{
			return id > 0 && FMDB.Context.GamingBookings.AsNoTracking().Any(x =>
				x.HostId == id && x.VenueId == venue && x.Lesson && x.EarnedAt != null && x.ContractId == null);
		}
	}

	internal static bool Current(ICharacter actor, GamingTable place, GamingBooking work)
	{
		if (work.ActiveHostId != GameLedger.Identity(actor) || place.SurfaceId != work.SurfaceId ||
		    place.VenueId != work.VenueId || !place.Venue.Enabled ||
		    actor.Gameworld.Shops.Get(work.ShopId) is not { } shop ||
		    GamingDuty.For(actor, place.Venue, shop, work.Lesson) != new GamingDuty(work.JobId, work.ContractId))
		{
			return false;
		}

		var shift = GamingShift.Current(actor.Gameworld, place.Venue);
		return shift.Open && shift.Window == work.Window;
	}

	// The independent session is shared with the virtual ledger. Nested SaveChanges flush within
	// this transaction. No withdrawal against a bank account or other live object is permitted.
	private static bool Write(IFuturemud world, Func<FuturemudDatabaseContext, bool> apply,
		Func<FuturemudDatabaseContext, bool> receipt)
	{
		var sent = false;
		try
		{
			using var scope = FMDB.BeginIndependentScope(requireWrites: true);
			using var database = new FMDB();
			using var transaction = FMDB.Context.Database.BeginTransaction(IsolationLevel.Serializable);
			if (!apply(FMDB.Context))
			{
				return false;
			}

			FMDB.Context.SaveChanges();
			sent = true;
			transaction.Commit();
			return true;
		}
		catch (Exception ex)
		{
			world.DebugMessage($"Gaming booking could not be saved. {ex.GetType().Name}");
			return sent && GameLedger.Verify(receipt);
		}
	}

	internal static string Slot(long venueId, long day) => FormattableString.Invariant($"{venueId}/{day}");

	internal static bool Taken(GamingTable place, GamingShift shift)
	{
		var slot = Slot(place.VenueId, shift.Window);
		using (new FMDB())
		{
			return FMDB.Context.GamingBookings.Any(x => x.SlotKey == slot);
		}
	}

	internal static bool Start(ICharacter host, GamingTable place, bool lesson, out string reason)
	{
		if (FacilitySecurity.OnWatch(host))
		{
			reason = "Finish your watch before taking a hosting booking.";
			return false;
		}

		reason = "That hosting assignment is unavailable.";
		var venue = place.Venue;
		var shift = GamingShift.Current(host.Gameworld, venue);
		if (!shift.Open || venue.ShopId is not { } shopId || host.Gameworld.Shops.Get(shopId) is not { } shop ||
		    GameVenues.Furniture(host, place) is not { } furniture ||
		    CardSession.LayoutOn(furniture)?.Game?.Stake?.Illicit == true ||
		    !CardSession.CanObserve(host, host, furniture) || !host.CanManipulateItem(furniture).Truth ||
		    (lesson ? place.Service != GameVenues.Lesson : place.Service == GameVenues.Lesson && host.IsPlayerCharacter))
		{
			return false;
		}

		if (GamingDuty.For(host, venue, shop, lesson) is not { } duty)
		{
			reason = "You need the current hosting job or an on-duty employment contract with this establishment.";
			return false;
		}

		var id = GameLedger.Identity(host);
		var pc = host.IsPlayerCharacter;
		var fee = pc ? venue.Fee : 0m;
		if (pc && (fee <= 0 || !CanPay(shop, fee)))
		{
			reason = "The establishment cannot set aside the fee in exact coin right now.";
			return false;
		}

		var booking = new GamingBooking
		{
			Id = Guid.NewGuid().ToString("N"), HostId = id, ActiveHostId = id, JobId = duty.JobId,
			ContractId = duty.ContractId, Lesson = lesson, ShopId = shop.Id, VenueId = venue.Id,
			SurfaceId = place.SurfaceId, CurrencyId = shop.Currency.Id, Fee = fee, Window = shift.Window,
			StartedAt = RuntimeClock.UtcNow, SlotKey = pc ? Slot(venue.Id, shift.Window) : null,
			LessonKey = lesson && pc ? Slot(venue.Id, id) : null
		};

		var problem = "The booking could not be recorded. Check game host status before trying again.";
		var success = Write(host.Gameworld, db =>
		{
			if (db.GamingBookings.Any(x => x.ActiveHostId == id ||
				    x.ActiveHostId != null && x.SurfaceId == place.SurfaceId ||
				    booking.SlotKey != null && x.SlotKey == booking.SlotKey ||
				    booking.LessonKey != null && x.LessonKey == booking.LessonKey))
			{
				problem = "That assignment is already taken, or you have already completed this lesson.";
				return false;
			}

			if (fee > 0 && (!CanPay(shop, fee) || !VirtualCashLedger.Debit(shop, shop.Currency, fee, host,
				    host, "GamingBooking", "Reserve hosting fee", null, EmploymentClock.CurrentDateTime(shop),
				    out _, shop, booking.Id)))
			{
				problem = "The establishment cannot set aside the fee.";
				return false;
			}

			db.GamingBookings.Add(booking);
			return true;
		}, db => db.GamingBookings.Find(booking.Id) is not null);
		reason = success ? string.Empty : problem;
		return success;
	}

	internal static bool CanPay(IShop shop, decimal fee)
	{
		if (fee <= 0 || VirtualCashLedger.Balance(shop, shop.Currency) -
		    EmploymentFinanceService.ReservedForTasks(shop, shop.Currency) < fee)
		{
			return false;
		}

		var coins = shop.Currency.FindCoinsForAmount(fee, out var exact);
		return exact && coins.Sum(x => x.Key.Value * x.Value) == fee;
	}

	internal static bool Release(IFuturemud world, GamingBooking work) =>
		Write(world, db =>
		{
			if (db.GamingBookings.Find(work.Id) is not { ActiveHostId: not null } row)
			{
				return false;
			}

			if (row.Fee > 0)
			{
				if (world.Shops.Get(row.ShopId) is not { } shop ||
				    world.Currencies.Get(row.CurrencyId) is not { } currency)
				{
					return false;
				}

				VirtualCashLedger.Credit(shop, currency, row.Fee, null, null, "GamingBooking",
					"Release unearned hosting fee", EmploymentClock.CurrentDateTime(shop), shop, row.Id);
			}

			row.ActiveHostId = null;
			row.ReleasedAt = RuntimeClock.UtcNow;
			row.LessonKey = null;
			row.SlotKey = null;
			return true;
		}, db => db.GamingBookings.Find(work.Id)?.ReleasedAt is not null);

	internal static void Expire(IFuturemud world)
	{
		List<GamingBooking> active;
		using (new FMDB())
		{
			active = FMDB.Context.GamingBookings.AsNoTracking().Where(x => x.ActiveHostId != null).ToList();
		}

		foreach (var booking in active)
		{
			var place = GameVenues.Find(booking.SurfaceId);
			var shift = place is null ? default : GamingShift.Current(world, place.Venue);
			if (!shift.Open || shift.Window != booking.Window || place?.VenueId != booking.VenueId ||
			    !GamingDuty.StillEmployed(world, place.Venue, booking))
			{
				Release(world, booking);
			}
			else if (booking.RoundKey is { } round && booking.PlayedAt is null &&
			         !SameHand(booking, CardSession.LayoutOn(world.Items.Get(booking.SurfaceId))))
			{
				// Equipment destruction and failed recovery can remove a session without a final edit.
				// Retire its check only. A paid booking can resume and any wager has its own recovery.
				Write(world, db => ClearCheck(db, booking.SurfaceId, round),
					db => db.GamingBookings.Find(booking.Id)?.RoundKey is null);
			}
		}
	}
}
