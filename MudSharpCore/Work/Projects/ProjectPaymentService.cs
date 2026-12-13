using Microsoft.EntityFrameworkCore;
using MudSharp.Character.Name;
using MudSharp.Construction;
using MudSharp.Database;
using MudSharp.Economy;
using MudSharp.Economy.Currency;
using MudSharp.GameItems;
using MudSharp.GameItems.Prototypes;
using MudSharp.Models;
using MudSharp.Server;
using System.Data;
using System.Data.Common;
using System.IO;
using System.Net.Sockets;

#nullable enable

namespace MudSharp.Work.Projects;

public static class ProjectPaymentService
{
	private static readonly object InMemoryLock = new();
	private static readonly List<ProjectPayable> InMemoryPayables = new();

	private static bool UseInMemoryPayables => string.IsNullOrWhiteSpace(FMDB.ConnectionString);

	public static void ClearInMemoryForTests()
	{
		lock (InMemoryLock)
		{
			InMemoryPayables.Clear();
		}
	}

	public static bool CanCreateCash(ICurrency currency, decimal amount, out string error)
	{
		error = string.Empty;
		if (amount <= 0.0M)
		{
			return true;
		}

		if (currency.FindCoinsForAmount(amount, out var exact).Any() && exact)
		{
			return true;
		}

		error = "The currency system could not produce a cash pile for that amount.";
		return false;
	}

	public static bool TryGiveCash(ICharacter actor, ICurrency currency, decimal amount, out string message)
	{
		message = string.Empty;
		if (amount <= 0.0M)
		{
			return true;
		}

		var coins = currency.FindCoinsForAmount(amount, out var exact);
		if (!exact || !coins.Any())
		{
			message = "The currency system could not produce a cash pile for that amount.";
			return false;
		}

		var pile = CurrencyGameItemComponentProto.CreateNewCurrencyPile(currency, coins);
		pile.SetOwner(actor);
		if (actor.Body?.CanGet(pile, 0) == true)
		{
			actor.Body.Get(pile, silent: true);
			return true;
		}

		if (actor.Location is not null)
		{
			PlaceCashAtActor(pile, actor);
			message = "You couldn't hold the cash, so it has been placed at your feet.";
			return true;
		}

		pile.Delete();
		message = "You couldn't receive the cash right now.";
		return false;
	}

	internal static void PlaceCashAtActor(IGameItem pile, ICharacter actor)
	{
		pile.RoomLayer = actor.RoomLayer;
		pile.InsertAtSource(actor, true);
	}

	internal static bool TryReserveLabourPayment(IActiveProject project, ICharacter worker,
		IProjectLabourRequirement labour, ICurrency currency, decimal amount)
	{
		return TryReservePayable(project, worker, currency, amount, labour);
	}

	internal static bool TryRefundProjectReserve(IActiveProject project, ICharacter owner, ICurrency currency)
	{
		return TryReservePayable(project, owner, currency, null, null);
	}

	private static bool TryReservePayable(IActiveProject project, ICharacter recipient, ICurrency currency,
		decimal? wage, IProjectLabourRequirement? labour)
	{
		// Resolve world objects before opening the independent database session.
		var projectId = project.Id;
		var definitionId = project.ProjectDefinition.Id;
		var revision = project.ProjectDefinition.RevisionNumber;
		var projectName = project.Name;
		var ownerId = CharacterInstanceIdentityComparer.IdentityId(project.CharacterOwner);
		var recipientId = CharacterInstanceIdentityComparer.IdentityId(recipient);
		var type = labour is null ? ProjectPayableType.ProjectRefund : ProjectPayableType.Labour;
		var reason = labour is null
			? $"Unspent project funds returned from {projectName}"
			: $"Labour on {labour.Name} for project {projectName}";
		var ledgerReason = labour is null
			? $"Unspent funds returned from project {projectName}"
			: $"Labour payment for {recipient.PersonalName.GetName(NameStyle.FullName)} on {labour.Name}";

		ProjectPayable? DebitAndBuildPayable(out bool settled)
		{
			var amount = wage ?? VirtualCashLedger.Balance(project, currency);
			if (amount <= 0.0M)
			{
				settled = true;
				return null;
			}

			var payable = new ProjectPayable
			{
				ActiveProjectId = projectId,
				ProjectDefinitionId = definitionId,
				ProjectRevisionNumber = revision,
				ProjectName = projectName,
				ProjectOwnerCharacterId = ownerId,
				CharacterId = recipientId,
				CurrencyId = currency.Id,
				Amount = amount,
				PayableType = (int)type,
				ProjectLabourRequirementId = labour?.Id,
				RequirementName = labour?.Name,
				Reason = reason,
				EarnedAt = DateTime.UtcNow
			};

			settled = VirtualCashLedger.Debit(project, currency, amount, recipient, recipient,
				labour is null ? "ProjectRefund" : "ProjectPayable", ledgerReason, null, null, out _, project,
				$"Project #{projectId:N0}");
			return settled ? payable : null;
		}

		if (UseInMemoryPayables)
		{
			lock (InMemoryLock)
			{
				if (DebitAndBuildPayable(out var settled) is { } payable)
				{
					payable.Id = InMemoryPayables.Count + 1;
					InMemoryPayables.Add(payable);
				}

				return settled;
			}
		}

		long? committingPayableId = null;
		try
		{
			using var independent = FMDB.BeginIndependentScope(requireWrites: true);
			using var database = new FMDB();
			var context = FMDB.Context;
			using var transaction = context.Database.BeginTransaction(IsolationLevel.Serializable);
			if (DebitAndBuildPayable(out var settled) is not { } payable)
			{
				return settled;
			}

			context.ProjectPayables.Add(payable);
			context.SaveChanges();
			committingPayableId = payable.Id;
			transaction.Commit();
			return true;
		}
		catch (Exception failure) when (IsPaymentDatabaseFailure(failure))
		{
			// A lost commit response cannot distinguish a rollback from a committed payable.
			// Check the assigned ID using a clean session before reporting that it is safe to retry.
			if (committingPayableId is { } payableId)
			{
				using var independent = FMDB.BeginIndependentScope(requireWrites: true);
				using var database = new FMDB();
				if (FMDB.Context.ProjectPayables.AsNoTracking().Any(x => x.Id == payableId))
				{
					return true;
				}
			}

			ExceptionReporter.WriteFallback(null, ExceptionReporter.Format(failure,
				$"Project #{projectId} {type} payment rolled back", false));
			return false;
		}
	}

	internal static bool IsPaymentDatabaseFailure(Exception failure)
	{
		for (Exception? cause = failure; cause is not null; cause = cause.InnerException)
		{
			if (cause is DbException or DbUpdateException or TimeoutException or IOException or SocketException)
			{
				return true;
			}
		}

		return false;
	}

	public static IReadOnlyList<ProjectPayable> OutstandingPayablesFor(ICharacter actor)
	{
		var characterId = CharacterInstanceIdentityComparer.IdentityId(actor);
		if (UseInMemoryPayables)
		{
			lock (InMemoryLock)
			{
				return InMemoryPayables
					.Where(x => x.CharacterId == characterId && x.ClaimedAt is null)
					.OrderBy(x => x.EarnedAt)
					.ThenBy(x => x.Id)
					.ToList();
			}
		}

		using (new FMDB())
		{
			return FMDB.Context.ProjectPayables
			           .AsNoTracking()
			           .Where(x => x.CharacterId == characterId && x.ClaimedAt == null)
			           .OrderBy(x => x.EarnedAt)
			           .ThenBy(x => x.Id)
			           .ToList();
		}
	}

	public static bool TryClaimOutstanding(ICharacter actor, IBankAccount? bankAccount, out string message)
	{
		if (bankAccount is not null)
		{
			return TryClaimOutstandingToBank(actor, bankAccount, out message);
		}

		return TryClaimOutstandingCash(actor, out message);
	}

	private static bool TryClaimOutstandingToBank(ICharacter actor, IBankAccount bankAccount, out string message)
	{
		if (!bankAccount.IsAccountOwner(actor))
		{
			message = "You are not the owner of that bank account.";
			return false;
		}

		if (bankAccount.AccountStatus != BankAccountStatus.Active)
		{
			message = $"Bank account {bankAccount.AccountReference} is {bankAccount.AccountStatus.DescribeEnum()} and cannot receive project payments.";
			return false;
		}

		var characterId = CharacterInstanceIdentityComparer.IdentityId(actor);
		if (UseInMemoryPayables)
		{
			lock (InMemoryLock)
			{
				var payables = InMemoryPayables
				               .Where(x => x.CharacterId == characterId && x.ClaimedAt is null &&
				                           x.CurrencyId == bankAccount.Currency.Id)
				               .OrderBy(x => x.EarnedAt)
				               .ThenBy(x => x.Id)
				               .ToList();
				return ClaimBankPayables(actor, bankAccount, payables, out message);
			}
		}

		using (new FMDB())
		{
			var payables = FMDB.Context.ProjectPayables
			                   .Where(x => x.CharacterId == characterId && x.ClaimedAt == null &&
			                               x.CurrencyId == bankAccount.Currency.Id)
			                   .OrderBy(x => x.EarnedAt)
			                   .ThenBy(x => x.Id)
			                   .ToList();
			var result = ClaimBankPayables(actor, bankAccount, payables, out message);
			FMDB.Context.SaveChanges();
			return result;
		}
	}

	private static bool ClaimBankPayables(ICharacter actor, IBankAccount bankAccount, List<ProjectPayable> payables,
		out string message)
	{
		if (!payables.Any())
		{
			message = $"You have no outstanding project payments in {bankAccount.Currency.Name} to deposit into {bankAccount.AccountReference}.";
			return false;
		}

		var total = payables.Sum(x => x.Amount);
		var reference = $"Project payment claim by {actor.PersonalName.GetName(NameStyle.FullName)}";
		bankAccount.DepositFromTransaction(total, reference);
		bankAccount.Bank.CurrencyReserves[bankAccount.Currency] += total;
		bankAccount.Bank.Changed = true;
		foreach (var payable in payables)
		{
			payable.ClaimedAt = DateTime.UtcNow;
			payable.ClaimedBankAccountId = bankAccount.Id;
			RecordCollectedLabourIncome(actor, payable);
		}

		message = $"You deposit {bankAccount.Currency.Describe(total, CurrencyDescriptionPatternType.ShortDecimal).ColourValue()} in project payments into {bankAccount.AccountReference.ColourName()}.";
		return true;
	}

	private static bool TryClaimOutstandingCash(ICharacter actor, out string message)
	{
		var characterId = CharacterInstanceIdentityComparer.IdentityId(actor);
		if (UseInMemoryPayables)
		{
			lock (InMemoryLock)
			{
				var payables = InMemoryPayables
				               .Where(x => x.CharacterId == characterId && x.ClaimedAt is null)
				               .OrderBy(x => x.EarnedAt)
				               .ThenBy(x => x.Id)
				               .ToList();
				return ClaimCashPayables(actor, payables, out message);
			}
		}

		using (new FMDB())
		{
			var payables = FMDB.Context.ProjectPayables
			                   .Where(x => x.CharacterId == characterId && x.ClaimedAt == null)
			                   .OrderBy(x => x.EarnedAt)
			                   .ThenBy(x => x.Id)
			                   .ToList();
			var result = ClaimCashPayables(actor, payables, out message);
			FMDB.Context.SaveChanges();
			return result;
		}
	}

	private static bool ClaimCashPayables(ICharacter actor, List<ProjectPayable> payables, out string message)
	{
		if (!payables.Any())
		{
			message = "You have no outstanding project payments to claim.";
			return false;
		}

		var messages = new List<string>();
		var claimedAny = false;
		foreach (var group in payables.GroupBy(x => x.CurrencyId).ToList())
		{
			var currency = actor.Gameworld.Currencies.Get(group.Key);
			if (currency is null)
			{
				messages.Add($"Project payments in missing currency #{group.Key:N0} could not be claimed.");
				continue;
			}

			var total = group.Sum(x => x.Amount);
			if (!TryGiveCash(actor, currency, total, out var cashMessage))
			{
				messages.Add($"{currency.Describe(total, CurrencyDescriptionPatternType.ShortDecimal)} could not be paid: {cashMessage}");
				continue;
			}

			foreach (var payable in group)
			{
				payable.ClaimedAt = DateTime.UtcNow;
				RecordCollectedLabourIncome(actor, payable);
			}

			claimedAny = true;
			messages.Add($"You collect {currency.Describe(total, CurrencyDescriptionPatternType.ShortDecimal).ColourValue()} in project payments.");
			if (!string.IsNullOrWhiteSpace(cashMessage))
			{
				messages.Add(cashMessage.ColourCommand());
			}
		}

		message = messages.ListToString(separator: "\n", conjunction: "", twoItemJoiner: "\n");
		return claimedAny;
	}

	internal static void RecordCollectedLabourIncome(ICharacter actor, ProjectPayable payable)
	{
		if (payable.PayableType != (int)ProjectPayableType.Labour || payable.Amount <= 0.0M)
		{
			return;
		}

		var project = payable.ActiveProjectId.HasValue
			? actor.Gameworld.ActiveProjects?.Get(payable.ActiveProjectId.Value) : null;
		var zoneId = project?.Location is { } location
			? actor.Gameworld.EconomicZones.FirstOrDefault(x => x.ZoneForTimePurposes == location.Zone)?.Id : null;
		actor.Gameworld.EconomyAnalytics?.RecordActivity(new EconomicActivityEvent(
			EconomicActivityType.ProjectPayment, EconomicVolumeClassification.Exchange,
			payable.CurrencyId, payable.Amount, zoneId, payable.ProjectOwnerCharacterId, "Character",
			payable.CharacterId, "Character", payable.Id, "ProjectPayable", payable.Reason));
	}
}
