#nullable enable

using System.Xml.Linq;

namespace MudSharp.Character;

/// <summary>
/// One serialised scan's bounded cache of read-only XML trees. Each transaction
/// reads current rows and decodes all typed fields against its own targets. In
/// particular, never cache resolved body ownership or a decision to remove a row.
/// </summary>
internal sealed class PhysicalReferenceDocuments
{
	private const int MaximumEntries = 4096;
	private const int MaximumCharacters = 2 * 1024 * 1024;
	private const int MaximumDocument = 8192;
	private readonly Dictionary<string, XElement> _documents = new(StringComparer.Ordinal);
	private int _characters;

	internal XElement Parse(string value)
	{
		if (_documents.TryGetValue(value, out var cached)) return cached;
		var root = XElement.Parse(value);
		if (value.Length <= MaximumDocument && _documents.Count < MaximumEntries &&
		    _characters + value.Length <= MaximumCharacters)
		{
			_documents.Add(value, root);
			_characters += value.Length;
		}

		return root;
	}

	internal void Clear()
	{
		_documents.Clear();
		_characters = 0;
	}
}
