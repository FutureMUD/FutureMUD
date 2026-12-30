#nullable enable
using System.Globalization;
using System.Runtime.CompilerServices;
using MudSharp.Accounts;
using MudSharp.Community;
using MudSharp.Construction;
using MudSharp.Economy.Lending;
using MudSharp.TimeAndDate;
using MudSharp.TimeAndDate.Date;
using MudSharp.TimeAndDate.Time;

namespace MudSharp.Economy.Civil;

/// <summary>One charter in a financial jurisdiction. Identifiers refer to installed world objects.</summary>
internal sealed partial record Municipality
{
	public MunicipalJusticePolicy? Justice { get; init; }
	public long ZoneId { get; init; }
	public long PhysicalZoneId { get; init; }
	public long CurrencyId { get; init; }
	public long CivicClanId { get; init; }
	public long CourtClanId { get; init; }
	public long LordshipClanId { get; init; }
	public long DeskId { get; init; }
	public long BoardId { get; init; }
	public long[] BoardRooms { get; init; } = [];
	public long[] CouncilRoomIds { get; init; } = [];
	public long[] RetainerIds { get; init; } = [];
	public Dictionary<string, long> StaffIds { get; init; } = [];
	public Dictionary<string, long> Stations { get; init; } = [];
	public string PublicName { get; init; } = "Civic administration";
	public string Directions { get; init; } = "";
	public string ClerkKey { get; init; } = "Clerk";
	public string[] PublicClerks { get; init; } = [];
	public int Opens { get; init; } = 8;
	public int Closes { get; init; } = 18;
}

internal sealed record MunicipalHours(long Elapsed);
internal sealed record MunicipalEntry(long At, string Date, string Message);
internal sealed record MunicipalNotices(List<MunicipalEntry> Items);
internal sealed record MunicipalServiceRecord(long At, string[] Days, Dictionary<string, string[]> Activities);

internal static partial class MunicipalService
{
	internal const string CharterKind = "Municipality";
	private const string HoursKind = "MunicipalHours";
	private const string ServiceKind = "MunicipalService";
	private const string NoticeKind = "MunicipalNotices";
	private const string RegisterKey = "current";

	private sealed class Runtime
	{
		internal readonly TimeProvider Clock = RuntimeClock.TimeProvider;
		internal readonly Dictionary<long, long> Initial = [];
		internal readonly Dictionary<string, long> Warnings = [];
		internal long Start;
	}

	private static readonly ConditionalWeakTable<IFuturemud, Runtime> Runtimes = new();

	internal static Municipality? Office(IFuturemud world, long zoneId) =>
		CivilRegistry.For(world).Get<Municipality>(zoneId, CharterKind, zoneId.ToString(CultureInfo.InvariantCulture));

	internal static IReadOnlyList<Municipality> Offices(IFuturemud world) =>
		CivilRegistry.For(world).All<Municipality>(CharterKind);

	internal static void SaveCharter(IFuturemud world, Municipality office) =>
		CivilRegistry.For(world).Put(office.ZoneId, CharterKind, office.ZoneId.ToString(CultureInfo.InvariantCulture), office);

	internal static void Attach(IFuturemud world)
	{
		if (!CivilRegistry.For(world).HasRecords(CharterKind) || Runtimes.TryGetValue(world, out _)) return;
		var clock = new Runtime();
		clock.Start = clock.Clock.GetTimestamp();
		foreach (var entry in Offices(world))
		{
			if (Office(world, entry.ZoneId) != entry || world.EconomicZones.Get(entry.ZoneId) is null ||
			    world.Rooms.Get(entry.DeskId)?.Zone.Id != entry.PhysicalZoneId ||
			    entry.CivicClanId == 0 || entry.CourtClanId == 0 || entry.LordshipClanId == 0 ||
			    entry.StaffIds.Values.Distinct().Count() != entry.StaffIds.Count ||
			    entry.StaffIds.Keys.Any(x => !entry.Stations.ContainsKey(x)))
			{
				throw new InvalidOperationException($"Invalid municipal charter in economic zone #{entry.ZoneId}.");
			}

			clock.Initial[entry.ZoneId] = ReadHours(world, entry);
		}

		Runtimes.Add(world, clock);
		world.HeartbeatManager.TenSecondHeartbeat += () => Tick(world);
	}

	private static long ReadHours(IFuturemud world, Municipality office) =>
		CivilRegistry.For(world).Get<MunicipalHours>(office.ZoneId, HoursKind, RegisterKey)?.Elapsed ?? 0;

	// Do not subtract a saved UTC date. An offline server must not age a remand or an office term of inactivity.
	internal static long Seconds(IFuturemud world, Municipality office) =>
		Runtimes.TryGetValue(world, out var runtime) && runtime.Initial.TryGetValue(office.ZoneId, out var start)
			? start + Math.Max(0L, (long)runtime.Clock.GetElapsedTime(runtime.Start).TotalSeconds)
			: ReadHours(world, office);

	internal static MudDateTime Date(IFuturemud world, Municipality office) =>
		world.EconomicZones.Get(office.ZoneId)?.FinancialPeriodReferenceCalendar.CurrentDateTime ??
		throw new InvalidOperationException("The charter requires a jurisdiction with a calendar.");

	internal static bool Officer(ICharacter actor, long appointmentId) =>
		appointmentId > 0 && actor.ClanMemberships.Any(x =>
			!x.IsArchivedMembership && x.Appointments.Any(a => a.Id == appointmentId));

	internal static ICharacter? AtPost(IFuturemud world, Municipality office, string key)
	{
		if (string.IsNullOrEmpty(key) || !office.StaffIds.TryGetValue(key, out var id) ||
		    !office.Stations.TryGetValue(key, out var station)) return null;
		foreach (var role in new[] { key }.Concat(office.Substitutes.GetValueOrDefault(key) ?? []))
		{
			var npc = world.NPCs.Get(office.StaffIds.GetValueOrDefault(role));
			if (npc is { IsPlayerCharacter: false, Combat: null, Movement: null } &&
		       npc.Location?.Id == station && npc.State.IsAble() && !npc.State.IsInStatis() &&
		       npc.RoomLayer == RoomLayer.GroundLevel) return npc;
		}
		return null;
	}

	internal static void Tick(IFuturemud world)
	{
		foreach (var office in Offices(world))
		{
			var now = Seconds(world, office);
			if (now > ReadHours(world, office))
			{
				CivilRegistry.For(world).Put(office.ZoneId, HoursKind, RegisterKey, new MunicipalHours(now));
			}

			// A missed purchase or a delayed ballot must never block a prisoner’s review.
			RunService(world, office, JusticePulse);
			RunService(world, office, FinancePulse);
			RunService(world, office, CouncilPulse);
			RunService(world, office, WorkPulse);
			RunService(world, office, WatchPulse);
			RunService(world, office, ReliefPulse);
		}
	}

	private static void RunService(IFuturemud world, Municipality office, Action<IFuturemud, Municipality> action)
	{
		try
		{
			action(world, office);
		}
		catch (Exception exception) when (exception is InvalidOperationException || LoanService.IsDatabaseFailure(exception))
		{
			var key = $"{office.ZoneId}/{action.Method.Name}";
			if (Runtimes.TryGetValue(world, out var run))
			{
				var time = Seconds(world, office);
				if (run.Warnings.TryGetValue(key, out var next) && time < next) return;
				run.Warnings[key] = time + 300;
			}

			MudSharp.Server.ExceptionReporter.WriteFallback(null,
				MudSharp.Server.ExceptionReporter.Format(exception, $"Municipal operation {key} deferred", false));
		}
	}

	private static MunicipalServiceRecord? RecordFor(IFuturemud world, Municipality office, long id) =>
		CivilRegistry.For(world).Get<MunicipalServiceRecord>(office.ZoneId, ServiceKind, id.ToString(CultureInfo.InvariantCulture));

	internal static int ServiceDays(IFuturemud world, Municipality office, long id) =>
		RecordFor(world, office, id)?.Days.Length ?? 0;

	internal static int ActivityDays(IFuturemud world, Municipality office, long id, string activity) =>
		RecordFor(world, office, id)?.Activities.GetValueOrDefault(activity)?.Length ?? 0;

	internal static long LastService(IFuturemud world, Municipality office, long id) =>
		RecordFor(world, office, id)?.At ?? 0;

	internal static MunicipalServiceRecord AddService(MunicipalServiceRecord? prior, long time, string day, string activity)
	{
		static string[] AppendOnce(string[]? days, string day) =>
			(days ?? []).Append(day).Distinct(StringComparer.Ordinal).TakeLast(120).ToArray();

		var map = new Dictionary<string, string[]>(prior?.Activities ?? [], StringComparer.OrdinalIgnoreCase);
		map[activity] = AppendOnce(map.GetValueOrDefault(activity), day);
		return new MunicipalServiceRecord(time, AppendOnce(prior?.Days, day), map);
	}

	internal static void Credit(ICharacter actor, Municipality office, string activity, bool practice = false)
	{
		if (!actor.IsPlayerCharacter || actor.IsGuest || string.IsNullOrWhiteSpace(activity)) return;
		var world = actor.Gameworld;
		var id = CharacterInstanceIdentityComparer.IdentityId(actor);
		var prior = RecordFor(world, office, id);
		var updated = AddService(prior, Seconds(world, office),
			Date(world, office).Date.GetRoundtripString(), activity.ToLowerInvariant());
		if (practice) updated = updated with { At = prior?.At ?? 0, Days = prior?.Days ?? [] };
		CivilRegistry.For(world).Put(office.ZoneId, ServiceKind, id.ToString(CultureInfo.InvariantCulture), updated);
		if (!practice) ObserveCouncilService(world, office, id, activity);
	}

	private static MunicipalNotices ReadNotices(IFuturemud world, Municipality office) =>
		CivilRegistry.For(world).Get<MunicipalNotices>(office.ZoneId, NoticeKind, RegisterKey) ?? new MunicipalNotices([]);

	internal static void Notice(IFuturemud world, Municipality office, string message)
	{
		if (string.IsNullOrWhiteSpace(message)) return;
		var entries = ReadNotices(world, office).Items;
		var time = Date(world, office);
		var entry = new MunicipalEntry(Seconds(world, office), time.Date.GetRoundtripString(), message);
		var recent = new MunicipalNotices(entries.Append(entry).TakeLast(32).ToList());
		CivilRegistry.For(world).Put(office.ZoneId, NoticeKind, RegisterKey, recent);
		if (world.Boards.Get(office.BoardId) is not { } board) return;
		var title = message.Split('\n')[0];
		board.MakeNewPost(office.PublicName, title.Length > 70 ? title[..67] + "..." : title, message);
		foreach (var post in board.Posts.Where(x => x.AuthorName == office.PublicName)
			         .OrderByDescending(x => x.PostTime).Skip(32).ToList())
			board.DeletePost(post);
	}
}
