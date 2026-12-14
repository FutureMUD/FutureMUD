using MudSharp.Character;
using MudSharp.Economy.Currency;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MudSharp.Economy
{
    /// <summary>
    /// A shop must settle these payments before removing the goods from stock.
    /// </summary>
    public interface IShopCheckoutPayment : IPaymentMethod
    {
        bool TryTakePayment(decimal price);
        string PaymentFailureMessage { get; }

        /// <summary>Keep each delivered item separate when the payer must account for it by ID.</summary>
        bool PreservePurchasedItemIdentity => false;
    }

    public interface IPaymentMethod
    {
        decimal AccessibleMoneyForPayment();
        ICurrency Currency { get; }
        void TakePayment(decimal price);
        decimal AccessibleMoneyForCredit();
        void GivePayment(decimal price);
    }
}
