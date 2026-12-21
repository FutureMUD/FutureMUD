using MudSharp.Framework;
using MudSharp.Character;
using MudSharp.Framework.Revision;
using MudSharp.TimeAndDate;
using MudSharp.TimeAndDate.Intervals;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MudSharp.Economy;

public interface IShopper : IEditableItem
{
    IEconomicZone EconomicZone { get; }
    RecurringInterval ShoppingInterval { get; }
    MudDateTime NextShop { get; }
    void DoShop();
    /// <summary>Runs one additional visit without advancing the calendar or consuming a scheduled one-off visit.</summary>
    string RunExtraVisit(ICharacter staff);
    IShopper Clone(string name);
    string ShopperType { get; }
}
