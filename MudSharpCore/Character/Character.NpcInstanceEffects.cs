#nullable enable

using System.Xml.Linq;

namespace MudSharp.Character;

public partial class Character
{
	// Secondary instance XML is also owned by form/projection metadata. Only
	// replace the per-body effects restored here, preserving every other node.
	internal static bool IsNpcInstanceEffect(XElement element) =>
		element.Name == "Effect" && (string?)element.Element("Type") is
			"NpcScenePrivacy" or "NpcAgentPause" or "NpcEmbodiedIntent" or "NpcAnimalSleep";

	internal static string MergeNpcInstanceEffects(string saved, XElement live)
	{
		var root = XElement.Parse(saved);
		root.Elements().Where(IsNpcInstanceEffect).Remove();
		root.Add(live.Elements().Where(IsNpcInstanceEffect));
		return root.ToString();
	}

	internal string CaptureNpcAgentEffects() => IsPrimaryInstance
		? SaveEffects().ToString()
		: MergeNpcInstanceEffects(InstanceEffectData, SaveEffects());

	private void RestoreNpcInstanceEffects()
	{
		if (IsPrimaryInstance || InstanceEffectData is "<Effects/>" or "<Effects />") return;
		var selected = new XElement("Effects", XElement.Parse(InstanceEffectData).Elements().Where(IsNpcInstanceEffect));
		if (!selected.HasElements) return;
		LoadEffects(selected);
		ScheduleCachedEffects();
	}
}
