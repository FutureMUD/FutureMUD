using System;
using System.Collections.Generic;
using System.Linq;

#nullable enable

namespace MudSharp.Economy.Employment;

public enum EmploymentManagerGoalCategory
{
	Administration,
	Finance,
	Production,
	Stock
}

public sealed record EmploymentManagerGoalDefinition(
	string Key,
	EmploymentManagerGoalCategory Category,
	ManagerGoalType GoalType,
	string Syntax,
	EmploymentAuthoritySet DefaultRequiredAuthority,
	string Summary,
	IReadOnlyCollection<string> SuggestedConditions,
	IReadOnlyCollection<string> SuggestedActions,
	IReadOnlyCollection<string>? Aliases = null);

public static class EmploymentManagerGoalCatalog
{
	private static readonly EmploymentManagerGoalDefinition[] Definitions =
	[
		Definition("cashfloatlow", EmploymentManagerGoalCategory.Finance,
			ManagerGoalType.MaintainMinimumPhysicalCashFloat,
			"goals draft new cashfloatlow <description>",
			EmploymentAuthority.WithdrawBusinessCash,
			"Restores physical register or till cash when it falls below a configured minimum by creating float-fill, issue, or settlement work.",
			Examples(
				"goals condition float all below <minimum amount>",
				"goals condition float register <selector> below <minimum amount>"),
			Examples(
				"goals step authorise <amount> for low cash float adjustment",
				"goals step float fill <amount> [register <selector>]",
				"goals step physicalfloat issue|settle ..."),
			Aliases("cashfloat", "cash", "float", "lowcash", "lowfloat", "cashfloatmin", "physicalcashfloatlow")),
		Definition("sweepfloat", EmploymentManagerGoalCategory.Finance,
			ManagerGoalType.SweepExcessFloat,
			"goals draft new sweepfloat <description>",
			EmploymentAuthority.WithdrawBusinessCash | EmploymentAuthority.ApprovePurchases,
			"Sends excess till cash to working funds or the linked bank account while retaining change.",
			Examples("goals condition sweep <keep> [above <trigger>] [to funds|bank] [max <amount>]"),
			Examples(),
			Aliases("floatsweep", "excessfloat")),
		Definition("cashfloathigh", EmploymentManagerGoalCategory.Finance,
			ManagerGoalType.MaintainMaximumPhysicalCashFloat,
			"goals draft new cashfloathigh <description>",
			EmploymentAuthority.WithdrawBusinessCash,
			"Reduces physical register or till cash when it rises above a configured maximum by creating skim, return, deposit, or settlement work.",
			Examples(
				"goals condition float all atleast <maximum amount>",
				"goals condition float register <selector> atleast <maximum amount>"),
			Examples(
				"goals step authorise <amount> for high cash float adjustment",
				"goals step float skim <amount> [register <selector>]",
				"goals step physicalfloat return|settle ...",
				"goals step bankdeposit <amount>"),
			Aliases("highcash", "highfloat", "cashfloatmax", "physicalcashfloathigh")),
		Definition("taxes", EmploymentManagerGoalCategory.Finance,
			ManagerGoalType.PayTaxes,
			"goals draft new taxes <description>",
			EmploymentAuthority.PayTaxes,
			"Monitors supported host tax liabilities and creates authorised tax-payment work when configured thresholds are reached.",
			Examples(
				"goals condition tax owing above <amount>"),
			Examples(
				"goals step authorise <amount> for tax payment",
				"goals step paytax <amount|all>"),
			Aliases("tax", "paytaxes", "taxpayment")),
		Definition("accounts", EmploymentManagerGoalCategory.Finance,
			ManagerGoalType.PayShopAccountsOwing,
			"goals draft new accounts <description>",
			EmploymentAuthority.UseStoreAccount,
			"Monitors other shop line-of-credit balances and creates payment work when owing balances exceed configured thresholds.",
			Examples(
				"goals condition shopaccount <shop id|name> account <account id|name> owing above <amount>"),
			Examples(
				"goals step authorise <amount> for store account payment",
				"goals step storepay <shop id|name> account <account id|name> amount <amount>"),
			Aliases("shopaccounts", "storeaccounts", "payaccounts", "owing")),
		Definition("equipment", EmploymentManagerGoalCategory.Stock,
			ManagerGoalType.MaintainEquipment,
			"goals draft new equipment <description>",
			EmploymentAuthority.ManageStockRules | EmploymentAuthority.ManageCraftRules,
			"Recover, service and replenish the registered equipment for one approved requirement.",
			Examples("goals condition equipment <requirement>"),
			Examples("The goal generates custody, service or capped replacement steps."),
			Aliases("maint equipment", "maintainequipment")),
		Definition("buystock", EmploymentManagerGoalCategory.Stock,
			ManagerGoalType.MaintainPurchasedMerchandiseStock,
			"goals draft new buystock <description>",
			EmploymentAuthority.ManageStockRules | EmploymentAuthority.ApprovePurchases |
			EmploymentAuthority.ManageDeliveryRoutes,
			"Buy goods for a shop or stall, or replenish a private shop stockroom. Order the missing count or weight. The spending limit applies to the whole trip.",
			Examples(
				"goals condition buystock <merchandise> below <quantity> from <shop> max <amount>",
				"goals condition buyinputs <non-sale merchandise> below <quantity> from <shop> max <amount>",
				"goals condition buystock <commodity> below 5kg batch 1kg from <shop> max <amount>",
				"goals condition buyinputs <non-sale commodity> below 750g from <shop> max <amount>"),
			Examples("The goal generates authorisation, reservation, purchase and stock transfer steps."),
			Aliases("buyinputs")),
		Definition("craftstock", EmploymentManagerGoalCategory.Stock,
			ManagerGoalType.MaintainCraftedMerchandiseStock,
			"goals draft new craftstock <description>",
			EmploymentAuthority.ManageStockRules | EmploymentAuthority.ManageCraftRules,
			"Maintains shop stock levels for crafted merchandise by creating station and craft-trigger work when stock falls below target.",
			Examples(
				"goals condition stock merch <id|name> below <quantity>",
				"goals condition stock inputs <non-sale merchandise> atleast <quantity>",
				"goals condition item <prototype|*item|&tag|keyword> in <here|room id> atleast <quantity>"),
			Examples(
				"goals draft risk spoilage <0|1|2> (optional retries after a lost batch)",
				"goals step station <craft station selector|here>",
				"goals step craft <craft id|craft name>",
				"goals step stocktransfer to self merch <id|name> destination <shopfront room id>"),
			Aliases("craftedstock", "merchandisecraft", "stockcraft")),
		Definition("craftmaterials", EmploymentManagerGoalCategory.Production,
			ManagerGoalType.MaintainCraftMaterialSupply,
			"goals draft new craftmaterials <description>",
			EmploymentAuthority.ManageStockRules |
			EmploymentAuthority.ApprovePurchases |
			EmploymentAuthority.ManageDeliveryRoutes,
			"Maintains materials required for crafting merchandise by creating buy, retrieve, load, unload, or delivery tasks.",
			Examples(
				"goals condition commodity <material[|tag][|name=value...]> in <here|room id> below <weight>",
				"goals condition item <prototype|*item|&tag|keyword> in <here|room id> below <quantity>"),
			Examples(
				"goals step authorise <amount> for craft materials",
				"goals step purchase <quantity|weight> <merchandise|item|commodity> from <shop|any> [max <amount>]",
				"goals step getid|gettag|commodity ... from <here|room ids...>",
				"goals step deliver to <here|room id>"),
			Aliases("materials", "supplies", "buymaterials", "retrievematerials")),
		Definition("restaurantingredients", EmploymentManagerGoalCategory.Stock,
			ManagerGoalType.MaintainRestaurantIngredientStock,
			"goals draft new restaurantingredients <description>",
			EmploymentAuthority.ManageStockRules |
			EmploymentAuthority.ApprovePurchases |
			EmploymentAuthority.ManageDeliveryRoutes,
			"Maintains kitchen ingredient-container stock required to craft a configured number of every active craft-backed restaurant menu item.",
			Examples(
				"goals condition restaurantstock 30 [from <shop|any>] [max <amount>]"),
			Examples(
				"Generated automatically from active craft menu inputs and configured ingredient containers"),
			Aliases("restaurantstock", "kitchenstock", "menustock", "mealstock")),
		Definition("hospitalconsumables", EmploymentManagerGoalCategory.Stock,
			ManagerGoalType.MaintainHospitalConsumableStock,
			"goals draft new hospitalconsumables <description>",
			EmploymentAuthority.ManageStockRules |
			EmploymentAuthority.ApprovePurchases |
			EmploymentAuthority.ManageDeliveryRoutes,
			"Maintains hospital supply-room consumables required by active services by purchasing deficits for a configured number of procedure repeats.",
			Examples(
				"goals condition hospitalstock consumables 30 [from <shop|any>] [max <amount>]"),
			Examples(
				"Generated automatically from active service consumable requirements"),
			Aliases("medicalconsumables", "hospitalstock", "medstock", "procedurestock")),
		Definition("hospitaltools", EmploymentManagerGoalCategory.Stock,
			ManagerGoalType.MaintainHospitalReusableEquipmentStock,
			"goals draft new hospitaltools <description>",
			EmploymentAuthority.ManageStockRules |
			EmploymentAuthority.ApprovePurchases |
			EmploymentAuthority.ManageDeliveryRoutes,
			"Maintains reusable hospital tools for configured service repeats, counting supply-room stock, theatre stock, and tools carried by medical staff.",
			Examples(
				"goals condition hospitalstock tools 5 [from <shop|any>] [max <amount>]"),
			Examples(
				"Generated automatically from active service reusable-tool requirements"),
			Aliases("medicaltools", "hospitalreusables", "proceduretools")),
		Definition("hospitaltheatreconsumables", EmploymentManagerGoalCategory.Stock,
			ManagerGoalType.MaintainHospitalTheatreConsumableStock,
			"goals draft new hospitaltheatreconsumables <description>",
			EmploymentAuthority.ManageStockRules |
			EmploymentAuthority.ManageDeliveryRoutes,
			"Stages hospital consumables from supply rooms into operating theatres for a configured number of active-service procedure repeats.",
			Examples(
				"goals condition hospitaltheatre consumables 1"),
			Examples(
				"Generated automatically from active service consumable and treatment-supply requirements"),
			Aliases("theatreconsumables", "operatingtheatreconsumables", "hospitalstagedconsumables", "theatresupplies", "hospitaltheatre")),
		Definition("hospitaltheatretools", EmploymentManagerGoalCategory.Stock,
			ManagerGoalType.MaintainHospitalTheatreReusableEquipmentStock,
			"goals draft new hospitaltheatretools <description>",
			EmploymentAuthority.ManageStockRules |
			EmploymentAuthority.ManageDeliveryRoutes,
			"Stages reusable hospital tools from supply rooms into operating theatres for a configured number of active-service procedure repeats.",
			Examples(
				"goals condition hospitaltheatre tools 1"),
			Examples(
				"Generated automatically from active service reusable-tool requirements"),
			Aliases("theatretools", "operatingtheatretools", "hospitalstagedtools", "theatreequipment")),
		Definition("payroll", EmploymentManagerGoalCategory.Finance,
			ManagerGoalType.KeepEmploymentPayrollCurrent,
			"goals draft new payroll <description>",
			EmploymentAuthority.ManagePayroll,
			"Keeps accrued employment wage liabilities current by creating authorised payroll settlement work when payables or overdue days exceed configured thresholds.",
			Examples(
				"goals condition payroll outstanding above <count>",
				"goals condition payroll amount above <amount>",
				"goals condition payroll overdue above <days>"),
			Examples(
				"goals step payroll settle all [reason]",
				"goals step board Payroll = Review wage liabilities."),
			Aliases("wages", "payables", "payrollsettle")),
		Definition("bankbalancelow", EmploymentManagerGoalCategory.Finance,
			ManagerGoalType.MaintainMinimumBusinessFunds,
			"goals draft new bankbalancelow <description>",
			EmploymentAuthority.WithdrawBusinessCash,
			"Restores employer virtual cash or available funds when supported host finance balances fall below a configured minimum.",
			Examples(
				"goals condition account cash below <amount>",
				"goals condition account available below <amount>"),
			Examples(
				"goals step authorise <amount> for business cash reserve",
				"goals step bankwithdraw <amount>",
				"goals step board Finance = Restore business cash reserve."),
			Aliases("cashreserve", "cashlow", "banklow", "businessfundslow")),
		Definition("bankbalancehigh", EmploymentManagerGoalCategory.Finance,
			ManagerGoalType.MaintainMaximumBusinessFunds,
			"goals draft new bankbalancehigh <description>",
			EmploymentAuthority.DepositBusinessCash,
			"Deposits excess employer virtual cash when supported host finance balances rise above a configured maximum.",
			Examples(
				"goals condition account cash atleast <amount>",
				"goals condition account available atleast <amount>"),
			Examples(
				"goals step authorise <amount> for business cash deposit",
				"goals step bankdeposit <amount>",
				"goals step board Finance = Deposit excess business cash."),
			Aliases("cashhigh", "bankhigh", "businessfundshigh")),
		Definition("profitability", EmploymentManagerGoalCategory.Administration,
			ManagerGoalType.EnsureProfitability,
			"goals draft new profitability <description>",
			EmploymentAuthority.AdjustPrices,
			"Protects the pre-tax sale price after discounts. Set the markup on each line and enter a batch cost, supplier inputs or both.",
			Examples(
				"goals condition margin <line> <markup%> [cost <amount>] [batch <units>] [yield <success%>]",
				"goals condition input <line> <supplier> <input line> <count|mass>"),
			Examples(),
			Aliases("ensureprofitability", "replacementcost")),
		Definition("pricemargin", EmploymentManagerGoalCategory.Administration,
			ManagerGoalType.AdjustPricesForProfit,
			"goals draft new pricemargin <description>",
			EmploymentAuthority.AdjustPrices,
			"Maintains profitability targets by creating executable merchandise base-price changes or native shop deal actions.",
			Examples(
				"goals condition marketprice merch <id|name> effective below <amount>",
				"goals condition marketprice merch <id|name> multiplier above <amount>"),
			Examples(
				"goals step price merch <id|name> <amount>",
				"goals step sale create seasonal sale target all adjustment -10% expires 7 days",
				"goals step board Pricing = Review listed merchandise prices."),
			Aliases("pricing", "prices", "margin", "profitmargin")),
		Definition("staffing", EmploymentManagerGoalCategory.Administration,
			ManagerGoalType.MaintainStaffingLevels,
			"goals draft new staffing <description>",
			EmploymentAuthority.CreateJobOpenings,
			"Maintains staffing levels by creating executable job-opening administration steps when roles have too few active employees or open positions.",
			Examples(
				"goals condition staffing role employee active below <count>",
				"goals condition staffing role crafter combined below <count>"),
			Examples(
				"goals step jobopening create role employee positions <count> pay fixed <amount> hourly",
				"goals step jobopening create role crafter positions <count> pay fixed <amount> hourly authority default",
				"goals step board Staffing = A role needs hiring review."),
			Aliases("staff", "headcount", "employees", "openings"))
	];

	private static readonly Dictionary<string, EmploymentManagerGoalDefinition> Lookup =
		Definitions
			.SelectMany(x => new[] { x.Key }.Concat(x.Aliases ?? Array.Empty<string>())
				.Select(alias => (Alias: alias, Definition: x)))
			.ToDictionary(x => x.Alias, x => x.Definition, StringComparer.InvariantCultureIgnoreCase);

	public static IReadOnlyCollection<EmploymentManagerGoalDefinition> All => Definitions;

	public static IReadOnlyCollection<EmploymentManagerGoalCategory> Categories =>
		Definitions
			.Select(x => x.Category)
			.Distinct()
			.OrderBy(x => x)
			.ToList();

	public static EmploymentManagerGoalDefinition? Get(string keyOrAlias)
	{
		return Lookup.GetValueOrDefault(keyOrAlias);
	}

	public static EmploymentManagerGoalDefinition? ForGoalType(ManagerGoalType goalType)
	{
		return Definitions.FirstOrDefault(x => x.GoalType == goalType);
	}

	public static IReadOnlyCollection<EmploymentManagerGoalDefinition> ForCategory(string categoryOrAlias)
	{
		return Enum.TryParse<EmploymentManagerGoalCategory>(categoryOrAlias, true, out var category)
			? Definitions
			  .Where(x => x.Category == category)
			  .OrderBy(x => x.Key)
			  .ToList()
			: [];
	}

	private static EmploymentManagerGoalDefinition Definition(string key, EmploymentManagerGoalCategory category,
		ManagerGoalType goalType, string syntax, EmploymentAuthority authority, string summary,
		IReadOnlyCollection<string> suggestedConditions, IReadOnlyCollection<string> suggestedActions,
		IReadOnlyCollection<string>? aliases = null)
	{
		return new EmploymentManagerGoalDefinition(key, category, goalType, syntax,
			new EmploymentAuthoritySet(authority), summary, suggestedConditions, suggestedActions, aliases);
	}

	private static IReadOnlyCollection<string> Examples(params string[] examples)
	{
		return examples;
	}

	private static IReadOnlyCollection<string> Aliases(params string[] aliases)
	{
		return aliases;
	}
}
