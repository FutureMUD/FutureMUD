#nullable enable

using MudSharp.Framework.Units;
using MudSharp.GameItems;
using MudSharp.Models;
using MudSharp.Work.Crafts;
using MudSharp.Work.Crafts.Inputs;
using MudSharp.Work.Crafts.Products;

namespace MudSharp.RPG.Merits.CharacterMerits;

/// <summary>
/// A grant names an approved craft revision. Replacing a recipe, reordering products or adding a
/// new component cannot silently transfer a benefit to a different product.
/// </summary>
public sealed class CraftSpecialisationMerit : CharacterMeritBase
{
	private const string Kind = "Craft Specialisation";
	internal abstract record Technique(int Revision);
	internal sealed record Finish(int Revision, long Product, ItemQuality Ceiling) : Technique(Revision);
	internal sealed record Recovery(int Revision, long Product, double Mass) : Technique(Revision);
	internal sealed record Kitchen(int Revision) : Technique(Revision)
	{
		internal HashSet<(long Original, long Alternate)> Substitutes { get; } = [];
	}

	private readonly Dictionary<long, Technique> _recipes = [];

	private CraftSpecialisationMerit() { }

	private CraftSpecialisationMerit(IFuturemud world, string name)
		: base(world, name, Kind, "@ specialise|specialises in certain crafts") => DoDatabaseInsert();

	internal CraftSpecialisationMerit(Merit merit, IFuturemud world) : base(merit, world)
	{
		foreach (var entry in XElement.Parse(merit.Definition).Elements("Recipe"))
		{
			var id = (long)entry.Attribute("craft")!;
			var revision = (int)entry.Attribute("revision")!;
			if (entry.Element("Kitchen") is { } k)
			{
				var kitchen = new Kitchen(revision);
				foreach (var swap in k.Elements("Substitute"))
					kitchen.Substitutes.Add(((long)swap.Attribute("original")!, (long)swap.Attribute("alternate")!));
				_recipes.Add(id, kitchen);
			}
			else if (entry.Element("Finish") is { } f)
			{
				var ceiling = (ItemQuality)(int)f.Attribute("ceiling")!;
				if (Enum.IsDefined(ceiling)) _recipes.Add(id, new Finish(revision, (long)f.Attribute("product")!, ceiling));
			}
			else if (entry.Element("Recovery") is { } r)
			{
				var mass = (double)r.Attribute("mass")!;
				if (double.IsFinite(mass) && mass > 0)
					_recipes.Add(id, new Recovery(revision, (long)r.Attribute("product")!, mass));
			}
		}
	}

	protected override XElement SaveSubtypeDefinition(XElement root)
	{
		foreach (var (id, rule) in _recipes.OrderBy(x => x.Key))
		{
			var node = rule switch
			{
				Finish f => new XElement("Finish", new XAttribute("product", f.Product), new XAttribute("ceiling", (int)f.Ceiling)),
				Recovery r => new XElement("Recovery", new XAttribute("product", r.Product), new XAttribute("mass", r.Mass)),
				Kitchen k => new XElement("Kitchen", k.Substitutes.Order().Select(x => new XElement("Substitute",
					new XAttribute("original", x.Original), new XAttribute("alternate", x.Alternate)))),
				_ => throw new InvalidOperationException()
			};
			root.Add(new XElement("Recipe", new XAttribute("craft", id), new XAttribute("revision", rule.Revision), node));
		}
		return root;
	}

	internal static IEnumerable<Technique> For(ICharacter worker, ICraft craft)
	{
		foreach (var merit in worker.Merits.OfType<CraftSpecialisationMerit>())
		{
			if (merit._recipes.TryGetValue(craft.Id, out var rule) && rule.Revision == craft.RevisionNumber &&
			    ((ICharacterMerit)merit).Applies(worker))
				yield return rule;
		}
	}

	public static void RegisterMeritInitialiser()
	{
		MeritFactory.RegisterMeritInitialiser(Kind, (row, world) => new CraftSpecialisationMerit(row, world));
		MeritFactory.RegisterBuilderMeritInitialiser(Kind, (world, name) => new CraftSpecialisationMerit(world, name));
		MeritFactory.RegisterMeritHelp(Kind, "Improves selected recipes, measured yields or use of leftovers",
			new CraftSpecialisationMerit().HelpText);
	}

	protected override string SubtypeHelp => $@"{base.SubtypeHelp}
	#3finish <craft id> <product number> <ceiling>#0 - raise finished prepared food one grade up to the ceiling
	#3recovery <craft id> <product number> <mass>#0 - recover some trimming loss as a measured commodity
	#3kitchen <craft id>#0 - combine compatible remnants and offset one stale ingredient penalty
	#3substitute <craft id> <original proto> <alternate proto>#0 - toggle a compatible prepared ingredient
	#3forget <craft id>#0 - remove a technique
Each craft has one technique on this merit. Setting a technique binds the current revision.";

	protected override void SubtypeShow(ICharacter actor, StringBuilder sb)
	{
		foreach (var (id, rule) in _recipes.OrderBy(x => x.Key))
		{
			var craft = Gameworld.Crafts.Get(id, rule.Revision);
			var text = rule switch
			{
				Finish f => $"one grade up to {f.Ceiling.Describe()} on product ID {f.Product}",
				Recovery r => $"recover up to {Gameworld.UnitManager.DescribeExact(r.Mass, UnitType.Mass, actor)} on product ID {r.Product}",
				Kitchen k => "use remnants and recover one stale grade" + string.Concat(k.Substitutes.Order()
					.Select(x => $", #{x.Alternate} for #{x.Original}")),
				_ => throw new InvalidOperationException()
			};
			sb.AppendLine($"\t#{id}r{rule.Revision} {craft?.Name ?? "(missing)"} - {text}");
		}
	}

	public override bool BuildingCommand(ICharacter actor, StringStack command)
	{
		var action = command.PopForSwitch();
		if (action is not ("finish" or "recovery" or "kitchen" or "substitute" or "forget"))
			return base.BuildingCommand(actor, command.GetUndo());

		if (!long.TryParse(command.PopSpeech(), out var id))
		{
			actor.Send("Which craft ID?");
			return false;
		}
		if (action == "forget")
		{
			if (!_recipes.Remove(id))
			{
				actor.Send("This merit has no technique for that recipe.");
				return false;
			}
			Changed = true;
			actor.Send("You remove that technique.");
			return true;
		}
		if (Gameworld.Crafts.Get(id) is not { Status: Framework.Revision.RevisionStatus.Current } craft)
		{
			actor.Send("Choose a current craft.");
			return false;
		}

		var revision = craft.RevisionNumber;
		if (action == "substitute")
		{
			if (_recipes.GetValueOrDefault(id) is not Kitchen kitchen || kitchen.Revision != revision ||
			    !long.TryParse(command.PopSpeech(), out var original) || !long.TryParse(command.PopSpeech(), out var alternate) ||
			    original == alternate || !craft.Inputs.OfType<CommodityInput>().Any(x => x.PortionItem == original && original > 0) ||
			    !FoodPortion.Suitable(Gameworld.ItemProtos.Get(alternate), 0))
			{
				actor.Send("Choose a kitchen recipe, its portion prototype and a different simple prepared food.");
				return false;
			}
			var added = kitchen.Substitutes.Add((original, alternate));
			if (!added) kitchen.Substitutes.Remove((original, alternate));
			Changed = true;
			actor.Send(added ? "Those foods are now interchangeable for that input." : "You remove that substitution.");
			return true;
		}

		if (action == "kitchen")
		{
			if (!craft.Products.Any(x => x is CookedFoodProduct) &&
			    !craft.Inputs.OfType<CommodityInput>().Any(x => x.PortionItem > 0))
			{
				actor.Send("Choose a recipe with prepared food or a weighed food input.");
				return false;
			}
			if (_recipes.GetValueOrDefault(id) is not Kitchen old || old.Revision != revision)
				_recipes[id] = new Kitchen(revision);
		}
		else if (!int.TryParse(command.PopSpeech(), out var index) || index < 1 ||
		         craft.Products.ElementAtOrDefault(index - 1) is not { } product)
		{
			actor.Send("Choose a numbered success product from that recipe.");
			return false;
		}
		else if (action == "finish")
		{
			if (product.GetType() != typeof(CookedFoodProduct) ||
			    !command.SafeRemainingArgument.TryParseEnum<ItemQuality>(out var ceiling) || !Enum.IsDefined(ceiling))
			{
				actor.Send("Choose a cooked food product and its quality ceiling.");
				return false;
			}
			_recipes[id] = new Finish(revision, product.Id, ceiling);
		}
		else
		{
			var mass = Gameworld.UnitManager.GetBaseUnits(command.SafeRemainingArgument, UnitType.Mass, out var ok);
			if (!ok || !double.IsFinite(mass) || mass <= 0 || product is not CommodityProduct { YieldInput: 1 } ||
			    craft.Inputs.Count() != 1 || craft.Products.Any(x => x is not CommodityProduct { YieldInput: 1 } && x.GetType() != typeof(SimpleProduct)))
			{
				actor.Send("Choose a measured yield from a single input with known outputs and a positive mass.");
				return false;
			}
			_recipes[id] = new Recovery(revision, product.Id, mass);
		}
		Changed = true;
		actor.Send($"You set a technique for {craft.Name.ColourName()} revision {revision}.");
		return true;
	}
}
