#nullable enable

using MudSharp.Effects.Concrete;
using MudSharp.RPG.Law;

namespace MudSharp.Economy.Civil;

/// <summary>Bridge from authenticated records to a commissioned municipal court.</summary>
internal static partial class MunicipalService
{
	internal static bool DocumentaryCompatible(IFuturemud world, DocumentaryPolicy policy)
	{
		var office = JusticeOffice(world, policy.AuthorityId);
		return office is null || office.ZoneId == policy.ZoneId && office.Justice!.IntakeRoomId == policy.Intake &&
			office.Justice.CourtRoomId == policy.Court;
	}

	internal static bool DocumentaryRemand(ICharacter actor, DocumentaryPolicy policy) =>
		JusticeOffice(actor.Gameworld, policy.AuthorityId) is { } office && JusticeDesk(office, actor);

	internal static bool DocumentaryClerk(ICharacter actor, DocumentaryPolicy policy) =>
		JusticeOffice(actor.Gameworld, policy.AuthorityId) is { } office &&
		ReferenceEquals(AtPost(actor.Gameworld, office, "CourtNotary"), actor);

	internal static bool DocumentaryComplaint(ICharacter actor, DocumentaryPolicy policy, StringStack args)
	{
		var office = JusticeOffice(actor.Gameworld, policy.AuthorityId);
		if (office is null) return false;
		JusticeIntakeCommand(actor, office, "complaint", args);
		return true;
	}

	internal static bool DocumentaryRepresentative(ICharacter actor, ICrime crime)
	{
		var world = actor.Gameworld;
		var id = JusticeIdentity(actor);
		if (JusticeOffice(world, crime.LegalAuthority.Id) is { } office)
		{
			var item = JusticeCase(world, office, crime.Id);
			return item is not null && (item.DefenceRepresentativeId == id || item.PresentationRepresentativeId == id ||
				item.AdvocateId == id || item.PresenterId == id);
		}

		return !crime.HasBeenFinalised && crime.Criminal?.EffectsOfType<OnTrial>()
			.Any(x => x.LegalAuthority == crime.LegalAuthority && x.Crimes.Any(c => c.Id == crime.Id) &&
				(x.Defender is { } defender && JusticeIdentity(defender) == id ||
				 x.Prosecutor is { } presenter && JusticeIdentity(presenter) == id)) == true;
	}

	internal static bool DocumentaryOpen(ICrime crime)
	{
		var world = crime.Gameworld;
		var office = JusticeOffice(world, crime.LegalAuthority.Id);
		return office is null || JusticeCase(world, office, crime.Id)?.State is null or "Open" or "Claimed";
	}

	internal static bool DocumentaryJudge(ICharacter actor, DocumentaryPolicy policy, MunicipalJusticeComplaint receipt)
	{
		if (!DocumentaryRegistry.HumanJudge(actor)) return false;
		var world = actor.Gameworld;
		var office = JusticeOffice(world, policy.AuthorityId);
		if (office is null) return true;
		if (CouncilOnLeave(world, office, JusticeIdentity(actor))) return false;
		if (receipt.CrimeId is not long id)
			return Officer(actor, office.Justice!.JudgeAppointmentId) || Officer(actor, office.Justice.SeniorJudgeAppointmentId);
		return world.Crimes.Get(id) is { Criminal: { } defendant } crime &&
		       JusticeQualified(world, office, actor, crime, defendant, false);
	}

	internal static string DocumentaryStatus(ICrime crime)
	{
		var world = crime.Gameworld;
		if (JusticeOffice(world, crime.LegalAuthority.Id) is not { } office ||
		    JusticeCase(world, office, crime.Id) is not { } item)
			return crime.HasBeenFinalised ? "Finding entered." : "Awaiting hearing.";
		return $"Court · {item.State} · answer {item.Answer ?? "pending"}" +
			(item.Reasons is not null ? $"\nReasons · {item.Reasons}" : "") +
			(item.AppealReason is not null ? $"\nAppeal · {item.AppealReason}" : "") +
			(item.Restitution is { } order && item.Guilty != false
				? $"\nRestitution {(item.State == "Final" ? "ordered" : "stayed")} · {order.Reason}" : "");
	}

	internal static RestitutionOrder? FinalRestitution(ICrime crime, DocumentaryCharge charge)
	{
		var world = crime.Gameworld;
		if (JusticeOffice(world, crime.LegalAuthority.Id) is not { } office)
			return DocumentaryRegistry.Receipt(world, charge.ZoneId, charge.Receipt)?.Restitution;
		return JusticeCase(world, office, crime.Id) is { State: "Final", Guilty: true } item ? item.Restitution : null;
	}

	internal static string RecordRestitution(ICharacter actor, ICrime crime, MunicipalJusticeComplaint receipt,
		RestitutionOrder order)
	{
		var world = actor.Gameworld;
		if (JusticeOffice(world, crime.LegalAuthority.Id) is not { } office)
		{
			if (!crime.HasBeenFinalised || !crime.HasBeenConvicted || receipt.Restitution is not null)
				return "A native court may record just one order after final conviction.";
			DocumentaryRegistry.Save(world, receipt with { Restitution = order });
			return "Restitution recorded against the advance. No transfer has been made.";
		}

		var item = JusticeCase(world, office, crime.Id);
		if (item is not { State: "Claimed" } || !JusticeJudgeAtDesk(world, office, actor, crime, item, out var defendant) ||
		    defendant is null || !JusticePresent(defendant, office.Justice!.CourtRoomId))
			return "Claim this hearing with the accused present before recording restitution.";
		SaveJusticeCase(world, office, AppendJustice(item with { Restitution = order },
			$"Restitution proposed by judge #{order.Judge} on advance #{order.Advance} · {order.Reason}"));
		return "Restitution proposed. It takes effect only after a final guilty finding.";
	}
}
