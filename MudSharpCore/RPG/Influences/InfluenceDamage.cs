using System;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using MudSharp.Body;
using MudSharp.Character;
using MudSharp.Form.Material;
using MudSharp.Framework;
using MudSharp.Health;

#nullable enable

namespace MudSharp.RPG.Influences;

internal static class InfluenceDamage
{
	internal static string SourceIdentity(long scaleId, long siteId, string ruleKey) =>
		JsonSerializer.Serialize(new { Scale = scaleId, Site = siteId, Rule = ruleKey });

	/// <summary>Deliver one authorised pulse to the actor's current body.</summary>
	public static void Apply(ICharacter actor, long scaleId, string ruleKey, InfluenceConflict rule)
	{
		if (rule.RecordOnly || actor.Location is not { } site || actor.Body is not { } body ||
			!double.IsFinite(rule.Damage) || !double.IsFinite(rule.Pain) || !double.IsFinite(rule.Stun) ||
			rule.Damage < 0 || rule.Pain < 0 || rule.Stun < 0 || rule.Damage + rule.Pain + rule.Stun <= 0)
			return;

		// Keep subsequent pulses on the same substantial surfaces for wound accumulation.
		// A tiny injury to every finger, toe and other appendage is expensive and hard to treat.
		var parts = body.Bodyparts.OfType<IExternalBodypart>()
			.DistinctBy(x => x.Id)
			.OrderByDescending(x => x.RelativeHitChance)
			.ThenBy(x => x.Id)
			.Take(rule.MaxParts)
			.ToArray();
		if (parts.Length == 0) return;
		var total = parts.Sum(x => Math.Max(0, x.RelativeHitChance));
		var source = SourceIdentity(scaleId, site.Id, ruleKey);
		var reaction = new Guid(SHA256.HashData(Encoding.UTF8.GetBytes(source)).AsSpan(0, 16));
		using var batch = ContinuousExposureDamage.BeginHealthBatch();
		foreach (var part in parts)
		{
			// A preceding wound or callback can change the actor's body or location.
			if (actor.State.IsDead() || !ReferenceEquals(actor.Body, body) || !ReferenceEquals(actor.Location, site)) break;
			if (!body.Bodyparts.Contains(part)) continue;
			var fraction = total > 0 ? Math.Max(0, part.RelativeHitChance) / total : 1.0 / parts.Length;
			if (fraction <= 0) continue;
			var context = new ExposureDamageContext(ExposureRoute.Influence, ExposureSourceKind.Influence,
				source, "influence", ruleKey, reaction, TargetBodyId: body.Id);
			var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(JsonSerializer.Serialize(new
				{ Source = source, Body = body.Id, Part = part.Id })));
			using var random = ExpressionEngine.Expression.PushRandom(new Random(BitConverter.ToInt32(bytes, 0)));
			var damage = new Damage
			{
				ExposureContext = context, TargetBody = body, Bodypart = part, DamageType = rule.DamageType,
				DamageAmount = rule.Damage * fraction, PainAmount = rule.Pain * fraction, StunAmount = rule.Stun * fraction
			};
			var wounds = body.PassiveSufferDamage(damage).Distinct().ToArray();
			ContinuousExposureDamage.ProcessWounds(body, wounds);
		}
	}
}
