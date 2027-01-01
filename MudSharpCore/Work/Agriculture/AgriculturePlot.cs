#nullable enable

using System.IO;
using MudSharp.Economy.Property;
using MudSharp.GameItems;
using MudSharp.Framework.Units;

namespace MudSharp.Work.Agriculture;

/// <summary>Optional limits on a single field. A missing Plot preserves the ordinary field rules.</summary>
internal sealed record AgriculturePlot(double CropScale = 1, double LabourScale = 1,
	IReadOnlyList<long>? Crops = null, IReadOnlyList<long>? Operations = null,
	long? HerdId = null, int Capacity = 0, long? JobId = null,
	IReadOnlyDictionary<long, IReadOnlyList<long>>? Planting = null, int DryLoss = 3, int WateringLimit = 100)
{
	internal static AgriculturePlot? For(IAgricultureFieldProfile? profile) =>
		(profile as AgricultureFieldProfile)?.Plot;

	internal static bool ValidScale(double scale) => scale is > 0 and <= 1;

	private static IReadOnlyList<long>? ReadIds(XAttribute? attribute)
	{
		if (attribute is null) return null;
		var ids = attribute.Value.Split(',', StringSplitOptions.TrimEntries).Select(long.Parse).Distinct().ToArray();
		if (ids.Any(x => x <= 0)) throw new InvalidDataException("Plot references must be positive.");
		return ids;
	}

	internal static AgriculturePlot? Load(XElement? element)
	{
		if (element is null) return null;
		var planting = element.Elements("Planting").ToDictionary(x => (long?)x.Attribute("crop") ?? 0,
			x => ReadIds(x.Attribute("seasons")) ?? throw new InvalidDataException("Missing planting seasons."));
		if (planting.ContainsKey(0) || planting.Keys.Any(x => x < 0)) throw new InvalidDataException("Missing planting crop.");
		var plot = new AgriculturePlot((double?)element.Attribute("cropScale") ?? 1,
			(double?)element.Attribute("labourScale") ?? 1, ReadIds(element.Attribute("crops")),
			ReadIds(element.Attribute("operations")), (long?)element.Attribute("herd"),
			(int?)element.Attribute("capacity") ?? 0, (long?)element.Attribute("job"),
			planting.Count > 0 ? planting : null, (int?)element.Attribute("dryLoss") ?? 3,
			(int?)element.Attribute("wateringLimit") ?? 100);
		if (!ValidScale(plot.CropScale) || !ValidScale(plot.LabourScale) ||
		    plot.JobId is <= 0 || plot.HerdId is <= 0 || plot.DryLoss is < 1 or > 3 ||
		    plot.WateringLimit is < 1 or > 100 ||
		    (plot.HerdId.HasValue ? plot.Capacity <= 0 : plot.Capacity != 0))
		{
			throw new InvalidDataException("Invalid agriculture plot scale, stock limit or job.");
		}

		return plot;
	}

	internal XElement Save() => new("Plot", new XAttribute("cropScale", CropScale),
		new XAttribute("labourScale", LabourScale),
		Crops is null ? null : new XAttribute("crops", string.Join(",", Crops)),
		Operations is null ? null : new XAttribute("operations", string.Join(",", Operations)),
		HerdId is { } herd ? new XAttribute("herd", herd) : null,
		HerdId.HasValue ? new XAttribute("capacity", Capacity) : null,
		JobId is { } job ? new XAttribute("job", job) : null,
		DryLoss == 3 ? null : new XAttribute("dryLoss", DryLoss),
		WateringLimit == 100 ? null : new XAttribute("wateringLimit", WateringLimit),
		Planting?.OrderBy(x => x.Key).Select(x => new XElement("Planting",
			new XAttribute("crop", x.Key), new XAttribute("seasons", string.Join(",", x.Value)))));

	private static string SeasonNames(IFuturemud world, IEnumerable<long> seasons) =>
		seasons.Select(x => world.Seasons.Get(x)?.DisplayName ?? "unknown season").ListToString();

	internal static bool CanPlant(IAgricultureCropDefinition crop, IAgricultureField field, out string reason)
	{
		if (For(field.Profile)?.Planting is not { } windows || !windows.TryGetValue(crop.Id, out var seasons))
			return crop.CanPlantIn(field, out reason);
		if (field.Room?.CurrentSeason(null) is { } season && seasons.Contains(season.Id))
		{
			reason = string.Empty;
			return true;
		}

		reason = $"Here you can plant {crop.Name} during {SeasonNames(field.Gameworld, seasons)}.";
		return false;
	}

	internal string? Restriction(IAgricultureOperation operation, IFrameworkItem? target)
	{
		if (Operations?.Contains(operation.Id) == false) return "That work is not available on this plot.";
		if (target is IAgricultureCropDefinition crop && Crops?.Contains(crop.Id) == false)
			return "That crop is not suitable for this plot.";
		if (target is IAgricultureHerdDefinition herd && HerdId.HasValue && HerdId != herd.Id)
			return "That kind of animal cannot be kept here.";
		return null;
	}

	internal string? StockRestriction(IAgricultureHerdDefinition herd, int present, int incoming)
	{
		if (!HerdId.HasValue) return null;
		if (HerdId != herd.Id) return "That kind of animal cannot be kept here.";
		return incoming > Capacity - present ? "There is not enough room in this enclosure." : null;
	}

	internal string Describe(ICharacter viewer, IAgricultureField? field = null)
	{
		var world = viewer.Gameworld;
		var sb = new StringBuilder();
		if (field is null)
		{
			sb.AppendLine($"Crop scale {CropScale.ToString("P3", viewer)}, labour {LabourScale.ToString("P2", viewer)}, dry weather loss {DryLoss.ToStringN0(viewer)}, watering limit {WateringLimit.ToStringN0(viewer)}.");
			if (JobId is { } job) sb.AppendLine($"Field job #{job.ToStringN0(viewer)} {world.JobListings.Get(job)?.Name}");
		}

		if (field is null && Planting is not null)
			foreach (var (cropId, seasons) in Planting)
				sb.AppendLine($"{world.AgricultureCropDefinitions.Get(cropId)?.Name} - {SeasonNames(world, seasons)}");
		if (Operations is not null)
		{
			var work = Operations.Select(x => world.AgricultureOperations.Get(x)).OfType<IAgricultureOperation>()
				.Where(x => field is null || (x.AllowedUses.Count == 0 ? x.RequiredUse == field.CurrentUse : x.AllowedUses.Contains(field.CurrentUse)));
			var choices = work.Select(x => $"{x.Name.ColourName()} ({x.Id.ToString("0", viewer)})").ToList();
			if (choices.Count > 0)
			{
				sb.AppendLine($"Field work: {choices.ListToString()}");
				if (field is not null)
					sb.AppendLine("Use " + "FIELD START <number> [crop or herd]".ColourCommand() + " to begin a project.");
			}
		}

		if (HerdId is { } id)
		{
			var herd = world.AgricultureHerdDefinitions.Get(id);
			sb.AppendLine($"Stock: {herd?.Name.ColourName() ?? "Unknown"}, limit {Capacity.ToStringN0Colour(viewer)}.");
			if (field is not null)
				sb.AppendLine($"Use {$"FIELD HERD ABSORB <animal> {id}".ColourCommand()} to pen an allied animal or {$"FIELD HERD DRAW {id} [count]".ColourCommand()} to bring stock out.");
		}

		if (Crops is not null && field?.CurrentCrop is null)
		{
			var crops = Crops.Select(x => world.AgricultureCropDefinitions.Get(x)).OfType<IAgricultureCropDefinition>().ToList();
			sb.AppendLine($"Suitable crops: {crops.Select(x => x.Name.ColourName()).ListToString()}");
			if (field is not null && (CropScale != 1 || Planting is not null))
			{
				var available = crops.Where(x => CanPlant(x, field, out _) && (CropScale == 1 || x.SeedRequirements.Count == 1))
					.Select(x => CropScale == 1 ? x.Name :
						$"{x.Name} ({world.UnitManager.DescribeExact(AgricultureProjectSizing.SeedWeight(x.SeedRequirements.Single(), CropScale), UnitType.Mass, viewer)})")
					.ToList();
				sb.AppendLine(available.Count == 0 ? "Nothing is in planting season here at present." :
					$"Plant now with the matching seed stock: {available.ListToString()}.");
			}
		}

		if (field?.CurrentCrop is { } crop && field.CropStage != AgricultureCropStage.Failed)
		{
			if (field.Moisture <= crop.MinimumMoisture + DryLoss * 3)
				sb.AppendLine("The roots need water soon.".Colour(Telnet.Yellow));
			else if (field.Moisture > crop.MaximumMoisture)
				sb.AppendLine("The soil is too wet for this crop.".Colour(Telnet.Yellow));
			if (field.Nutrients <= 55 || field.Weeds >= 55 || field.Pests >= 55)
				sb.AppendLine("The rows need tending.".Colour(Telnet.Yellow));
			if (field.CropStage is AgricultureCropStage.Harvestable or AgricultureCropStage.Overripe)
				sb.AppendLine("The crop is ready to harvest.".Colour(Telnet.Green));
		}

		return sb.ToString().TrimEnd();
	}

	internal static bool Authorised(IAgricultureField field, ICharacter? actor, bool livestock = false)
	{
		var plot = For(field.Profile);
		var title = field.Gameworld.Properties.FirstOrDefault(x => x.PropertyLocations.Contains(field.Room));
		if (title is null && plot?.JobId is null) return true;
		if (actor is null) return false;
		if (actor.IsAdministrator()) return true;
		if (title is null) return false;
		if (title.IsAuthorisedLeaseHolder(actor) ||
		    (plot is null || title.Lease is null) && title.IsAuthorisedOwner(actor)) return true;
		return !livestock && plot?.Employer(actor, title) is not null;
	}

	// The listing delegates operations only. It never grants title, keys, membership or animal custody.
	internal IFrameworkItem? Employer(ICharacter? actor, IProperty? property)
	{
		if (JobId is null || actor is null || property is null) return null;
		foreach (var job in actor.ActiveJobs)
		{
			if (job.Listing.Id != JobId || job.Listing.IsArchived || job.IsJobComplete || job.JobEnded is not null ||
			    job.JobDueToEnd is { } end && end <= job.Listing.EconomicZone.FinancialPeriodReferenceCalendar.CurrentDateTime)
				continue;

			var employer = job.Listing.Employer;
			if (!ItemOwnershipService.IsSupportedOwner(employer)) continue;
			if (property.Lease is { } lease)
			{
				if (lease.Leaseholder.Id == employer.Id &&
				    lease.Leaseholder.FrameworkItemType.EqualTo(employer.FrameworkItemType)) return employer;
				continue;
			}

			if (property.PropertyOwners.Any(x => x.OwnerId == employer.Id && x.ShareOfOwnership > 0 &&
			    x.OwnerFrameworkItemType.EqualTo(employer.FrameworkItemType))) return employer;
		}

		return null;
	}
}
