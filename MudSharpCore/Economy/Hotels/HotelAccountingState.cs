#nullable enable

using System.Globalization;
using System.Xml.Linq;
using MudSharp.TimeAndDate;
using MudSharp.Economy.Property;

namespace MudSharp.Economy.Hotels;

internal sealed class HotelAccountingState
{
	private readonly Dictionary<string, decimal> _recognisedRent = new(StringComparer.Ordinal);

	public long? LastAssessedPeriodId { get; private set; }
	public decimal EarnedRoomRevenue { get; private set; }
	public bool IsEmpty => !LastAssessedPeriodId.HasValue && EarnedRoomRevenue == 0.0M && _recognisedRent.Count == 0;

	public decimal Accrue(IHotelRoomRental rental, MudDateTime through, MudDateTime activeFrom)
	{
		if (through <= activeFrom || through <= rental.StartTime || rental.EndTime <= activeFrom)
			return 0M;
		var duration = (rental.EndTime - rental.StartTime).Ticks;
		var elapsed = ((through < rental.EndTime ? through : rental.EndTime) - rental.StartTime).Ticks;
		return Accrue(RentalKey(rental), rental.RentalCharge, elapsed, duration,
			(activeFrom - rental.StartTime).Ticks);
	}

	internal decimal Accrue(string key, decimal charge, long elapsedTicks, long totalTicks, long exemptTicks = 0)
	{
		if (charge <= 0M || totalTicks <= 0 || elapsedTicks <= 0) return 0M;
		decimal Share(long ticks) => charge * ((decimal)Math.Clamp(ticks, 0L, totalTicks) / totalTicks);
		var target = Share(elapsedTicks);
		var prior = Math.Max(_recognisedRent.GetValueOrDefault(key), Share(exemptTicks));
		var earned = Math.Max(0M, target - prior);
		_recognisedRent[key] = Math.Max(prior, target);
		EarnedRoomRevenue += earned;
		return earned;
	}

	public decimal Complete(IHotelRoomRental rental, MudDateTime checkout, MudDateTime activeFrom)
	{
		// Checkout refunds only the security deposit. The final retained room charge becomes
		// earned here, even for an early departure. Only time after activation is taxable.
		var earned = checkout < activeFrom ? 0M : Accrue(rental, rental.EndTime, activeFrom);
		_recognisedRent.Remove(RentalKey(rental));
		return earned;
	}

	public (decimal EarnedRevenue, decimal Profit) Assess(long periodId, decimal eligiblePaidExpenses)
	{
		if (LastAssessedPeriodId >= periodId)
		{
			return (0.0M, 0.0M);
		}

		var earned = EarnedRoomRevenue;
		EarnedRoomRevenue = 0.0M;
		LastAssessedPeriodId = periodId;
		return (earned, earned - Math.Max(0.0M, eligiblePaidExpenses));
	}

	public string ToXml()
	{
		if (IsEmpty) return string.Empty;
		return new XElement("HotelAccounting",
			new XElement("LastAssessedPeriodId", LastAssessedPeriodId),
			new XElement("EarnedRoomRevenue", EarnedRoomRevenue.ToString(CultureInfo.InvariantCulture)),
			new XElement("RecognisedRentals", _recognisedRent.OrderBy(x => x.Key, StringComparer.Ordinal)
				.Select(x => new XElement("Rental", new XAttribute("Key", x.Key),
					new XAttribute("Amount", x.Value.ToString(CultureInfo.InvariantCulture)))))
		).ToString(SaveOptions.DisableFormatting);
	}

	public static HotelAccountingState FromXml(string? xml)
	{
		var result = new HotelAccountingState();
		if (string.IsNullOrWhiteSpace(xml)) return result;

		XElement root;
		try
		{
			root = XElement.Parse(xml);
		}
		catch
		{
			// Malformed legacy XML cannot be recovered; keep normal hotel operations available.
			return result;
		}

		result.LastAssessedPeriodId = long.TryParse(root.Element("LastAssessedPeriodId")?.Value,
			NumberStyles.Integer, CultureInfo.InvariantCulture, out var periodId) ? periodId : null;
		result.EarnedRoomRevenue = decimal.TryParse(root.Element("EarnedRoomRevenue")?.Value,
			NumberStyles.Number, CultureInfo.InvariantCulture, out var earned) ? Math.Max(0.0M, earned) : 0.0M;
		foreach (var rental in root.Element("RecognisedRentals")?.Elements("Rental") ?? [])
		{
			var key = (string?)rental.Attribute("Key");
			if (string.IsNullOrEmpty(key) ||
			    !decimal.TryParse((string?)rental.Attribute("Amount"), NumberStyles.Number,
				    CultureInfo.InvariantCulture, out var amount)) continue;
			result._recognisedRent[key] = Math.Max(0.0M, amount);
		}

		return result;
	}

	private static string RentalKey(IHotelRoomRental rental) =>
		$"{rental.Room.Room.Id}:{rental.GuestId}:{rental.StartTime.GetDateTimeString()}";
}
