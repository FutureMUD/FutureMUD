using MudSharp.Database;
using MudSharp.Framework.Save;
using MudSharp.FutureProg;
using MudSharp.FutureProg.Variables;
using MudSharp.GameItems;
using MudSharp.TimeAndDate;

namespace MudSharp.Economy.Property;

public class PropertyKey : SaveableItem, IPropertyKey
{
    public override string FrameworkItemType => "PropertyKey";

    public ProgVariableTypes Type => ProgVariableTypes.PropertyKey;
    public object GetObject => this;

    public IProgVariable GetProperty(string property)
    {
        return property.ToLowerInvariant() switch
        {
            "id" => new NumberVariable(Id),
            "name" => new TextVariable(Name),
            "property" => Property,
            "item" => GameItem is IProgVariable item
                ? item
                : new NullVariable(ProgVariableTypes.Item),
            "added" => AddedToPropertyOnDate,
            "replacementcost" => new NumberVariable(CostToReplace),
            "returned" => new BooleanVariable(IsReturned),
            _ => throw new NotSupportedException($"Unsupported property key property {property}.")
        };
    }

    public static void RegisterFutureProgCompiler()
    {
        ProgVariable.RegisterDotReferenceCompileInfo(ProgVariableTypes.PropertyKey,
            new Dictionary<string, ProgVariableTypes>(StringComparer.InvariantCultureIgnoreCase)
            {
                ["id"] = ProgVariableTypes.Number,
                ["name"] = ProgVariableTypes.Text,
                ["property"] = ProgVariableTypes.Property,
                ["item"] = ProgVariableTypes.Item,
                ["added"] = ProgVariableTypes.MudDateTime,
                ["replacementcost"] = ProgVariableTypes.Number,
                ["returned"] = ProgVariableTypes.Boolean
            },
            new Dictionary<string, string>(StringComparer.InvariantCultureIgnoreCase)
            {
                ["id"] = "The stable property-key identity.",
                ["name"] = "The property-key name.",
                ["property"] = "The property to which this key belongs.",
                ["item"] = "The live key item, or null if it no longer resolves.",
                ["added"] = "The in-world time when this key was added to the property.",
                ["replacementcost"] = "The recorded cost to replace this key.",
                ["returned"] = "Whether the key has been returned."
            });
    }

    public PropertyKey(Models.PropertyKey key, IProperty property, IFuturemud gameworld)
    {
        Gameworld = gameworld;
        _property = property;
        _id = key.Id;
        _name = key.Name;
        _isReturned = key.IsReturned;
        _addedToPropertyOnDate = MudDateTime.FromStoredStringOrFallback(key.AddedToPropertyOnDate, gameworld,
            StoredMudDateTimeFallback.CurrentDateTime, "PropertyKey", key.Id, key.Name, "AddedToPropertyOnDate");
        _costToReplace = key.CostToReplace;
        _gameItem = Gameworld.TryGetItem(key.GameItemId, true);
    }

    public PropertyKey(IFuturemud gameworld, IProperty property, string name, IGameItem item, MudDateTime addedDate,
        decimal costToReplace)
    {
        Gameworld = gameworld;
        _property = property;
        _name = name;
        _gameItem = item;
        _addedToPropertyOnDate = addedDate;
        _costToReplace = costToReplace;
        _isReturned = true;
        using (new FMDB())
        {
            Models.PropertyKey dbitem = new()
            {
                Name = Name,
                PropertyId = property.Id,
                GameItemId = GameItem.Id,
                IsReturned = IsReturned,
                AddedToPropertyOnDate = AddedToPropertyOnDate.GetDateTimeString(),
                CostToReplace = CostToReplace
            };
            FMDB.Context.PropertyKeys.Add(dbitem);
            FMDB.Context.SaveChanges();
            _id = dbitem.Id;
        }
    }

    #region Overrides of SaveableItem

    public override void Save()
    {
        Models.PropertyKey dbitem = FMDB.Context.PropertyKeys.Find(Id);
        dbitem.Name = Name;
        dbitem.GameItemId = GameItem.Id;
        dbitem.IsReturned = IsReturned;
        dbitem.AddedToPropertyOnDate = AddedToPropertyOnDate.GetDateTimeString();
        dbitem.CostToReplace = CostToReplace;
        Changed = false;
    }

    #endregion

    #region Implementation of IPropertyKey

    private IProperty _property;

    public IProperty Property
    {
        get => _property;
        set => _property = value;
    }

    private IGameItem _gameItem;

    public IGameItem GameItem
    {
        get => _gameItem;
        set
        {
            if (ReferenceEquals(_gameItem, value)) return;
            _gameItem = value;
            Changed = true;
        }
    }

    private MudDateTime _addedToPropertyOnDate;

    public MudDateTime AddedToPropertyOnDate
    {
        get => _addedToPropertyOnDate;
        set
        {
            _addedToPropertyOnDate = value;
            Changed = true;
        }
    }

    private decimal _costToReplace;

    public decimal CostToReplace
    {
        get => _costToReplace;
        set => _costToReplace = value;
    }

    private bool _isReturned;

    public bool IsReturned
    {
        get => _isReturned;
        set
        {
            if (_isReturned == value) return;
            _isReturned = value;
            Changed = true;
        }
    }

    public void Delete()
    {
        Gameworld.SaveManager.Abort(this);
        if (_id != 0)
        {
            using (new FMDB())
            {
                Gameworld.SaveManager.Flush();
                Models.PropertyKey dbitem = FMDB.Context.PropertyKeys.Find(Id);
                if (dbitem != null)
                {
                    FMDB.Context.PropertyKeys.Remove(dbitem);
                    FMDB.Context.SaveChanges();
                }
            }
        }
    }

    #endregion
}
