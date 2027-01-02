#nullable enable

using MudSharp.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;

namespace DatabaseSeeder.Seeders;

public partial class ItemSeeder
{
	internal static string[] SupportLocations(string name) => name switch
	{
		"Support_Limb" => ["lforearm", "rforearm", "lshin", "rshin"],
		"Support_Arm" => ["lforearm", "rforearm"],
		"Support_Leg" => ["lshin", "rshin"],
		"Support_Neck" => ["neck"],
		"Support_Finger" => ["lindexfinger", "rindexfinger", "lmiddlefinger", "rmiddlefinger",
			"lringfinger", "rringfinger", "lpinkyfinger", "rpinkyfinger", "lthumb", "rthumb"],
		_ => []
	};

	private void EnsureMedicalSupport(string name, string[] locations)
	{
		if (IsManifestAggregateRegistered("component", name)) return;

		// One profile per location. A single splint must never immobilise both sides of the body.
		var ids = _manifestCaptureOnly
			? locations.Select(location => $"Support_{location}")
			: ResolveSupportProfiles(locations).Select(id => id.ToString(System.Globalization.CultureInfo.InvariantCulture));
		var definition = new XElement("Definition",
			new XElement("Profiles", new XAttribute("Default", ids.First()),
				ids.Select(id => new XElement("Profile", id))));
		_nextPreIndustrialFoodComponentId = NextComponentId();
		UpsertPreIndustrialComponent(name, "A support worn over one injured body part.", "Immobilising",
			definition.ToString(SaveOptions.DisableFormatting));
	}

	private long[] ResolveSupportProfiles(string[] locations)
	{
		var body = _context!.BodyProtos.Single(x => x.Name == "Humanoid");
		var parts = _context.BodypartProtos.Where(x => x.BodyId == body.Id)
			.Select(x => x.Name).ToHashSet();
		var profiles = new List<WearProfile>();
		foreach (var location in locations)
		{
			if (!parts.Contains(location))
				throw new InvalidOperationException($"Humanoid wear location '{location}' is missing for a medical support.");

			var name = $"Support_{location}";
			var xml = new XElement("Profiles", new XElement("Profile",
				new XAttribute("Bodypart", location), new XAttribute("Mandatory", true),
				new XAttribute("NoArmour", true), new XAttribute("Transparent", false),
				new XAttribute("PreventsRemoval", true), new XAttribute("HidesSevered", false)));
			var profile = _context.WearProfiles.SingleOrDefault(x => x.Name == name);
			if (profile is null)
			{
				profile = new WearProfile
				{
					Name = name, BodyPrototypeId = body.Id, Type = "Direct",
					WearStringInventory = "secured to", WearAction1st = "strap", WearAction3rd = "straps",
					WearAffix = "on", Description = $"Support for the {location}.",
					WearlocProfiles = xml.ToString(SaveOptions.DisableFormatting)
				};
				_context.WearProfiles.Add(profile);
			}
			else if (profile.BodyPrototypeId != body.Id || profile.Type != "Direct" ||
			         !XNode.DeepEquals(XElement.Parse(profile.WearlocProfiles), xml))
			{
				throw new InvalidOperationException($"Existing wear profile '{name}' has conflicting coverage.");
			}
			else if (profile is { WearStringInventory: "secured to", WearAction1st: "secure", WearAction3rd: "secures",
			                      WearAffix: "to", RequireContainerIsEmpty: false } &&
			         profile.Description == $"Support for the {location}.")
			{
				// The wear command places the affix before the item. Only repair our original stock wording.
				profile.WearAction1st = "strap";
				profile.WearAction3rd = "straps";
				profile.WearAffix = "on";
			}
			profiles.Add(profile);
		}

		if (profiles.Any(profile => profile.Id == 0)) _context.SaveChanges();
		return profiles.Select(profile => profile.Id).ToArray();
	}
}
