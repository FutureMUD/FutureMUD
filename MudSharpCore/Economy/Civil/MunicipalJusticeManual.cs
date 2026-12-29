#nullable enable
using System;
using System.Linq;
using MudSharp.Character;
using MudSharp.RPG.Law;

namespace MudSharp.Economy.Civil;

internal static partial class MunicipalService
{
	/// <summary>Native manual judgement commands must use a live, case-specific claim.</summary>
	internal static bool CanManualJustice(ICharacter actor, ICharacter defendant, ILegalAuthority authority, out string error)
	{
		error = "";
		var world = actor.Gameworld;
		var office = JusticeOffice(world, authority.Id);
		if (office is null) return true;
		var policy = office.Justice!;
		var now = Seconds(world, office);
		if (ReferenceEquals(defendant, JusticeDefendant(world, office, JusticeIdentity(defendant))) &&
		    JusticePresent(actor, policy.CourtRoomId) && JusticePresent(defendant, policy.CourtRoomId) &&
		    authority.KnownCrimesForIndividual(defendant).Any(crime =>
			    JusticeCase(world, office, crime.Id) is { State: "Claimed" } item &&
			    item.ClaimantId == JusticeIdentity(actor) && item.ClaimUntil > now &&
			    JusticeQualified(world, office, actor, crime, defendant, false))) return true;
		error = "Claim the case at the municipal court with municipal justice claim <crime id> before recording a finding.";
		return false;
	}

	/// <summary>Stage a manual finding, preserving the appeal window before any sentence is applied.</summary>
	internal static bool StageManualJustice(ICharacter actor, ICharacter defendant, ILegalAuthority authority,
		ICrime crime, bool guilty, PunishmentResult? sentence, out string message)
	{
		message = sentence?.Execution == true
			? "The municipal bench cannot impose a death sentence."
			: "The hearing is unavailable or your claim has expired.";
		var world = actor.Gameworld;
		var office = JusticeOffice(world, authority.Id);
		if (office is null) return false;
		var item = JusticeCase(world, office, crime.Id);
		if (item is null || item.State != "Claimed" || item.ClaimantId != JusticeIdentity(actor) ||
		    item.ClaimUntil <= Seconds(world, office) || string.IsNullOrWhiteSpace(item.Reasons) ||
		    !ReferenceEquals(defendant, JusticeDefendant(world, office, crime.CriminalId)) ||
		    crime.CriminalId != JusticeIdentity(defendant) || !ReferenceEquals(crime.LegalAuthority, authority) ||
		    sentence?.Execution == true || sentence?.BelowMinimumOverride is not (null or PunishmentKind.None))
			return false;
		if (guilty && DocumentaryRegistry.ManualOnly(crime) && !JusticeIndependentEvidence(crime, item))
		{
			message = "The bench needs independent corroboration even after an admission. Review the exhibits with CASEFILE SHOW.";
			return false;
		}
		if (!JusticeCanStage(world, office, crime, defendant, item, actor, false, guilty) ||
		    !JusticeSupport(world, office, crime, defendant, item, actor, out var presenter, out var advocate) ||
		    presenter is null || advocate is null) return false;
		StageJustice(world, office, crime, item, actor, guilty, sentence, presenter, advocate);
		message = "The finding is provisional. The court will allow the published period for review.";
		return true;
	}
}
