
namespace MudSharp.Work.Agriculture;

public class AgricultureFieldHerd : FrameworkItem, IAgricultureFieldHerd
{
	public AgricultureFieldHerd(long id, IAgricultureHerdDefinition definition, int headCount, double condition,
		int secondaryYieldPotential = 0)
	{
		_id = id;
		_name = definition?.Name ?? "Unknown Herd";
		Definition = definition;
		HeadCount = headCount;
		Condition = condition;
		SecondaryYieldPotential = secondaryYieldPotential.ClampScore();
	}

	// Managed enclosures retain primary identities. Open pasture may contain anonymous stock.
	internal List<long> Residents { get; } = [];

	internal XElement SaveDefinition() => new("Herd", new XAttribute("secondaryYield", SecondaryYieldPotential),
		Residents.Select(id => new XElement("Resident", new XAttribute("character", id))));

	internal void LoadResidents(XElement root)
	{
		Residents.AddRange(root.Elements("Resident").Select(x => (long?)x.Attribute("character") ?? 0));
		if (Residents.Any(x => x <= 0) || Residents.Count != Residents.Distinct().Count() ||
		    Residents.Count > 0 && Residents.Count != HeadCount)
			throw new System.IO.InvalidDataException($"Invalid livestock identities in herd #{Id}.");
	}

	public override string FrameworkItemType => "AgricultureFieldHerd";
	public IAgricultureHerdDefinition Definition { get; }
	public int HeadCount { get; internal set; }
	public double Condition { get; internal set; }
	public int SecondaryYieldPotential { get; internal set; }
}
