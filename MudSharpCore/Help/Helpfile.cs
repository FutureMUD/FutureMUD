using Microsoft.EntityFrameworkCore;
using MudSharp.CharacterCreation;
using MudSharp.Database;
using MudSharp.Framework.Save;
using MudSharp.Models;
using System.Numerics;
using System.Security.Principal;

namespace MudSharp.Help;

public class Helpfile : SaveableItem, IEditableHelpfile
{
    private readonly List<Tuple<IFutureProg, string>> _additionalTexts = new();

    /// <summary>
    ///     Private variable representing all tags for this helpfile
    /// </summary>
    private readonly List<string> _keywords;

    private string _category;

    private string _lastEditedBy;

    private DateTime _lastEditedDate;

    private string _publicText;

    private IFutureProg _rule;

    private string _subcategory;

    private string _tagLine;

    public Helpfile(Models.Helpfile helpfile, IFuturemud gameworld)
    {
        Gameworld = gameworld;
        _id = helpfile.Id;
        _name = helpfile.Name;
        _category = helpfile.Category;
        _subcategory = helpfile.Subcategory;
        _publicText = helpfile.PublicText;
        _tagLine = helpfile.TagLine;
        _keywords = helpfile.Keywords.Split(' ', StringSplitOptions.RemoveEmptyEntries).ToList();
        _lastEditedBy = helpfile.LastEditedBy;
        _lastEditedDate = helpfile.LastEditedDate;
        if (helpfile.RuleId.HasValue)
        {
            _rule = gameworld.FutureProgs.Get(helpfile.RuleId.Value);
        }

        foreach (HelpfilesExtraText et in helpfile.HelpfilesExtraTexts.OrderBy(x => x.DisplayOrder))
        {
            _additionalTexts.Add(Tuple.Create(gameworld.FutureProgs.Get(et.RuleId), et.Text));
        }
    }

    public override string FrameworkItemType => "NuHelpfile";

    string IHelpInformation.HelpName => Name;

    /// <summary>
    ///     Public property accessor for all Tags related to this helpfile
    /// </summary>
    List<string> IEditableHelpfile.Keywords => _keywords;

    public IEnumerable<string> Keywords => _keywords;

    /// <summary>
    ///     The help category to which this helpfile belongs
    /// </summary>
    public string Category
    {
        get => _category;
        set
        {
            _category = value;
            Changed = true;
        }
    }

    /// <summary>
    ///     The Subcategory to which this helpfile belongs
    /// </summary>
    public string Subcategory
    {
        get => _subcategory;
        set
        {
            _subcategory = value;
            Changed = true;
        }
    }

    /// <summary>
    ///     A short one-line summary of the content of the article, designed to be shown in help searches
    /// </summary>
    public string TagLine
    {
        get => _tagLine;
        set
        {
            _tagLine = value;
            Changed = true;
        }
    }

    /// <summary>
    ///     The public text of this helpfile, which all can see
    /// </summary>
    public string PublicText
    {
        get => _publicText;
        set
        {
            _publicText = value;
            Changed = true;
        }
    }

    /// <summary>
    ///     Contains rules about who may view this helpfile. Only people who meet all of the rules (if there are any) may view
    ///     the helpfile.
    /// </summary>
    public IFutureProg Rule
    {
        get => _rule;
        set
        {
            _rule = value;
            Changed = true;
        }
    }

    /// <summary>
    ///     The account name of the person who last edited this helpfile
    /// </summary>
    public string LastEditedBy
    {
        get => _lastEditedBy;
        set
        {
            _lastEditedBy = value;
            Changed = true;
        }
    }

    /// <summary>
    ///     The date on which this helpfile was last edited
    /// </summary>
    public DateTime LastEditedDate
    {
        get => _lastEditedDate;
        set
        {
            _lastEditedDate = value;
            Changed = true;
        }
    }

    public void SetName(string name)
    {
        _name = name;
        Changed = true;
    }

    /// <summary>
    ///     Additional fragments of text that will be displayed after the helpfile if certain rules are met
    /// </summary>
    public IEnumerable<Tuple<IFutureProg, string>> AdditionalTexts => _additionalTexts;

    List<Tuple<IFutureProg, string>> IEditableHelpfile.AdditionalTexts => _additionalTexts;

    public bool CanView(ICharacter actor)
    {
        return Rule == null || (Rule.ExecuteBool(actor));
    }

    public IEditableHelpfile GetEditableHelpfile => this;

    public string DisplayHelpFile(ICharacter actor)
    {
        StringBuilder sb = new();
        sb.AppendLine($"Help on {Name.TitleCase()}".GetLineWithTitleInner(actor, Telnet.Cyan, Telnet.BoldWhite));
        sb.AppendLine();
        sb.AppendLine($"Category: {Category.TitleCase().ColourValue()}");
        sb.AppendLine($"Subcategory: {Subcategory.TitleCase().ColourValue()}");
        sb.AppendLine($"Keywords: {Keywords.ListToColouredStringOr()}");
        sb.AppendLine($"Tagline: {TagLine.ProperSentences().ColourCommand()}");
        sb.AppendLine();
        sb.AppendLine(PublicText.Wrap(actor.InnerLineFormatLength));

        foreach (Tuple<IFutureProg, string> addition in AdditionalTexts.Where(x => x.Item1?.ExecuteBool(actor) == true))
        {
            sb.AppendLine();
            sb.AppendLine(addition.Item2.Wrap(actor.InnerLineFormatLength));
        }

        sb.AppendLine();
        sb.AppendLine(
            $"Last edited by {LastEditedBy.Proper().Colour(Telnet.Green)} on {LastEditedDate.GetLocalDateString(actor).Colour(Telnet.Green)}.");

        return sb.ToString();
    }

    public string DisplayHelpFile(IChargen chargen)
    {
        if (Rule is not null && (!Rule.MatchesParameters([ProgVariableTypes.Chargen]) || !Rule.ExecuteBool(chargen)))
        {
            return "There is no helpfile available on that topic.";
        }

        StringBuilder sb = new();
        sb.AppendLine($"Help on {Name.TitleCase()}".GetLineWithTitleInner(chargen, Telnet.Cyan, Telnet.BoldWhite));
        sb.AppendLine();
        sb.AppendLine($"Category: {Category.TitleCase().ColourValue()}");
        sb.AppendLine($"Subcategory: {Subcategory.TitleCase().ColourValue()}");
        sb.AppendLine($"Keywords: {Keywords.ListToColouredStringOr()}");
        sb.AppendLine($"Tagline: {TagLine.ProperSentences().ColourCommand()}");
        sb.AppendLine();
        sb.AppendLine(PublicText.Wrap(chargen.Account.InnerLineFormatLength));
        sb.AppendLine();
        sb.AppendLine(
            $"Last edited by {LastEditedBy.Proper().Colour(Telnet.Green)} on {LastEditedDate.GetLocalDateString(chargen.Account).Colour(Telnet.Green)}.");

        return sb.ToString();
    }

    #region ISaveable Members

    public override void Save()
    {
        using (new FMDB())
        {
            var dbhelp = FMDB.Context.Helpfiles.Include(x => x.HelpfilesExtraTexts).SingleOrDefault(x => x.Id == Id);
            if (dbhelp is null)
            {
                Changed = false;
                return;
            }

            dbhelp.Name = Name;
            dbhelp.Category = Category;
            dbhelp.Subcategory = Subcategory;
            dbhelp.PublicText = PublicText;
            dbhelp.TagLine = TagLine;
            dbhelp.LastEditedBy = LastEditedBy;
            dbhelp.LastEditedDate = LastEditedDate;
            dbhelp.RuleId = Rule?.Id;
            dbhelp.Keywords = _keywords.ListToString(separator: " ", conjunction: "");
            var existing = dbhelp.HelpfilesExtraTexts.ToDictionary(x => x.DisplayOrder);
            for (var index = 0; index < _additionalTexts.Count; index++)
            {
                if (!existing.Remove(index, out var row))
                {
                    row = new HelpfilesExtraText { DisplayOrder = index };
                    dbhelp.HelpfilesExtraTexts.Add(row);
                }

                row.RuleId = _additionalTexts[index].Item1.Id;
                row.Text = _additionalTexts[index].Item2;
            }

            FMDB.Context.HelpfilesExtraTexts.RemoveRange(existing.Values);
            FMDB.Context.SaveChanges();
        }

        Changed = false;
    }

    #endregion

    public void Delete()
    {
        Gameworld.SaveManager.Abort(this);
        if (_id != 0)
        {
            using (new FMDB())
            {
                Gameworld.SaveManager.Flush();
                var dbitem = FMDB.Context.Helpfiles.Include(x => x.HelpfilesExtraTexts).SingleOrDefault(x => x.Id == Id);
                if (dbitem != null)
                {
                    FMDB.Context.HelpfilesExtraTexts.RemoveRange(dbitem.HelpfilesExtraTexts);
                    FMDB.Context.Helpfiles.Remove(dbitem);
                    FMDB.Context.SaveChanges();
                }
            }
        }
    }

    public void DeleteExtraText(int index)
    {
        _additionalTexts.RemoveAt(index);
        Changed = true;
    }

    public void ReorderExtraText(int oldIndex, int newIndex)
    {
        _additionalTexts.SwapByIndex(oldIndex, newIndex);
        Changed = true;
    }
}
