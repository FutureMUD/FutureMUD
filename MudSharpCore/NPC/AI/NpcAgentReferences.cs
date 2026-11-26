#nullable enable
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using MudSharp.RPG.AIStorytellers;

namespace MudSharp.NPC.AI;

internal sealed record NpcAgentPassage(long DocumentId, string Revision, int Number, string Title, string Text)
{
	public string Handle => $"d{DocumentId}p{Number}";
}

internal sealed partial class NpcAgentReferences
{
	private sealed record IndexedPassage(NpcAgentPassage Passage, HashSet<string> Terms);
	private sealed record Document(IAIStorytellerReferenceDocument Source, string Revision,
		HashSet<string> TitleTerms, HashSet<string> Keywords, List<IndexedPassage> Passages);

	private readonly Dictionary<long, Document> _documents = [];
	private static readonly HashSet<string> StopWords = new(StringComparer.OrdinalIgnoreCase)
	{
		"a", "an", "the", "in", "it", "on", "of", "to", "is", "did", "that", "was", "what",
		"about", "before", "after", "when", "who", "why", "how", "me", "tell", "you", "and", "or"
	};

	[GeneratedRegex(@"[\p{L}\p{Nd}]+")]
	private static partial Regex Words();

	private static HashSet<string> Terms(string text) => Words().Matches(text.ToLowerInvariant())
		.Select(x => x.Value).Where(x => !StopWords.Contains(x)).ToHashSet();

	public static string Revision(IAIStorytellerReferenceDocument source) =>
		Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(string.Join("\u001f",
			source.Name, source.Keywords, source.FolderName, source.DocumentContents))));

	internal static List<string> SplitPassages(string content)
	{
		var passages = new List<string>();
		foreach (var paragraph in content.ReplaceLineEndings("\n").Split("\n\n", StringSplitOptions.RemoveEmptyEntries))
		{
			var remaining = paragraph.Trim();
			while (remaining.Length > 0)
			{
				var end = Math.Min(remaining.Length, 600);
				if (end < remaining.Length)
				{
					var space = remaining.LastIndexOf(' ', end - 1, end);
					if (space > end / 2) end = space;
					if (char.IsHighSurrogate(remaining[end - 1])) end--;
				}

				passages.Add(remaining[..end]);
				remaining = remaining[end..].TrimStart();
			}
		}
		return passages;
	}

	private Document Index(IAIStorytellerReferenceDocument source)
	{
		if (_documents.TryGetValue(source.Id, out var existing)) return existing;
		var revision = Revision(source);
		var passages = SplitPassages(source.DocumentContents)
			.Select((s, i) => new IndexedPassage(new NpcAgentPassage(source.Id, revision, i + 1, source.Name, s), Terms(s)))
			.ToList();
		return _documents[source.Id] = new Document(source, revision, Terms(source.Name), Terms(source.Keywords), passages);
	}

	public List<NpcAgentPassage> Search(AIControlledAI ai, string query, string history)
	{
		var now = Terms(query);
		var earlier = Terms(history);
		return NpcAgentStore.GrantedDocumentIds(ai.Id)
			.Select(id => ai.Gameworld.AIStorytellerReferenceDocuments.Get(id))
			.OfType<IAIStorytellerReferenceDocument>()
			.Select(Index)
			.SelectMany(doc => doc.Passages.Select(p => (p.Passage,
				Score: 4 * now.Count(p.Terms.Contains) + 2 * now.Count(doc.TitleTerms.Contains) +
				       now.Count(doc.Keywords.Contains) + earlier.Count(p.Terms.Contains))))
			.Where(x => x.Score > 0)
			.OrderByDescending(x => x.Score)
			.ThenBy(x => x.Passage.DocumentId)
			.ThenBy(x => x.Passage.Number)
			.Take(2)
			.Select(x => x.Passage)
			.ToList();
	}

	public void Clear() => _documents.Clear();

	public Dictionary<long, string> Fingerprints(AIControlledAI ai) => NpcAgentStore.GrantedDocumentIds(ai.Id)
		.Select(id => ai.Gameworld.AIStorytellerReferenceDocuments.Get(id))
		.OfType<IAIStorytellerReferenceDocument>()
		.ToDictionary(x => x.Id, x => Index(x).Revision);
}
