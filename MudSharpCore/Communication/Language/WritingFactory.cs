using MudSharp.Body.Traits;
using MudSharp.Character;
using MudSharp.Models;

namespace MudSharp.Communication.Language;

public static class WritingFactory
{
	internal static double AuthorSkill(IFuturemud gameworld, ICharacter author, string setting)
	{
		var id = gameworld.GetStaticLong(setting);
		return id > 0 ? AuthorSkill(author, gameworld.Traits.Get(id)) : 0.0;
	}

	internal static double AuthorSkill(ICharacter author, ITraitDefinition definition)
	{
		// An optional or retired skill has no owner scope to resolve.
		return definition is null ? 0.0 : author.GetTrait(definition)?.Value ?? 0.0;
	}

    public static IWriting LoadWriting(Writing writing, IFuturemud gameworld)
    {
        switch (writing.WritingType)
        {
            case "simple":
                return new SimpleWriting(writing, gameworld);
            case "composite":
                return new CompositeWriting(writing, gameworld);
            case "printed":
                return new PrintedWriting(writing, gameworld);
            default:
                throw new ApplicationException(
                    $"Unknown writing type in WritingFactory.LoadWriting: {writing.WritingType}");
        }
    }
}
