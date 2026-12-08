#nullable enable
using System.Xml.Linq;

namespace MudSharp.NPC;

internal sealed class GroupSpawnerRow(long templateId, int minimum, int target)
{
	public long TemplateId { get; } = templateId;
	public int Minimum { get; set; } = minimum;
	public int Target { get; set; } = target;
	public long? Condition { get; set; }
	public bool Refilling { get; set; }
	public bool NeedsRefill(int count) => count < Target && (Refilling || count < Minimum);
}

internal sealed class GroupSpawnerSettings
{
	public long? GroupId { get; set; }
	public long? Condition { get; set; }
	public int Batch { get; set; } = 1;
	public TimeSpan Interval { get; set; }
	public bool Visible { get; set; }
	public bool Survivor { get; set; }
	public long LastRow { get; set; }
	public DateTime? LastArrival { get; set; }
	public List<GroupSpawnerRow> Rows { get; } = [];

	public GroupSpawnerSettings CloneSettings()
	{
		var copy = Load(ToXml());
		copy.GroupId = null;
		copy.ResetProgress();
		return copy;
	}

	public void ResetProgress()
	{
		LastArrival = null;
		LastRow = 0;
		foreach (var row in Rows) row.Refilling = false;
	}

	public IEnumerable<GroupSpawnerRow> InTurnOrder()
	{
		var start = Rows.FindIndex(row => row.TemplateId == LastRow) + 1;
		return Rows.Skip(start).Concat(Rows.Take(start));
	}

	public XElement ToXml() => new("Definition",
		new XElement("Group", GroupId), new XElement("When", Condition),
		new XElement("Batch", Batch), new XElement("Interval", Interval),
		new XElement("Visible", Visible), new XElement("Survivor", Survivor),
		new XElement("LastRow", LastRow), new XElement("LastArrival", LastArrival),
		Rows.Select(row => new XElement("Member", new XAttribute("template", row.TemplateId),
			new XAttribute("minimum", row.Minimum), new XAttribute("target", row.Target),
			new XAttribute("refilling", row.Refilling),
			row.Condition.HasValue ? new XAttribute("when", row.Condition.Value) : null)));

	public static GroupSpawnerSettings Load(XElement xml)
	{
		var settings = new GroupSpawnerSettings
		{
			GroupId = long.TryParse(xml.Element("Group")?.Value, out var group) ? group : null,
			Condition = long.TryParse(xml.Element("When")?.Value, out var prog) ? prog : null,
			Batch = (int?)xml.Element("Batch") ?? 1,
			Interval = (TimeSpan?)xml.Element("Interval") ?? TimeSpan.Zero,
			Visible = (bool?)xml.Element("Visible") ?? false,
			Survivor = (bool?)xml.Element("Survivor") ?? false,
			LastRow = (long?)xml.Element("LastRow") ?? 0,
			LastArrival = xml.Element("LastArrival") is { Value.Length: > 0 } date ? (DateTime)date : null
		};
		foreach (var member in xml.Elements("Member"))
			settings.Rows.Add(new GroupSpawnerRow((long)member.Attribute("template")!, (int)member.Attribute("minimum")!,
				(int)member.Attribute("target")!) { Condition = (long?)member.Attribute("when"), Refilling = (bool?)member.Attribute("refilling") ?? false });
		return settings;
	}
}
