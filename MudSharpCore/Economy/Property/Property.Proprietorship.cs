#nullable enable

using MudSharp.Economy.Employment;

namespace MudSharp.Economy.Property;

public partial class Property
{
	internal static void TransferShopProprietorship(IShop shop, ICharacter? controller)
	{
		// Shop access is contractual. The legacy staff list still supplies builder and prog output.
		AssignPropertyProprietor(shop, controller);
		var controllerId = controller is null ? (long?)null : CharacterInstanceIdentityComparer.IdentityId(controller);
		foreach (var record in shop.EmployeeRecords
								   .Where(x => x.IsProprietor && x.EmployeeCharacterId != controllerId)
								   .ToList())
		{
			var retained = shop.EmploymentContracts
							   .Where(x => x.Employee.Id == record.EmployeeCharacterId &&
										   x.Status is EmploymentStatus.Active or EmploymentStatus.Suspended)
							   .ToList();
			if (retained.Count == 0)
			{
				shop.RemoveEmployee(record);
			}
			else if (retained.All(x => x.Role != EmploymentRole.Proprietor))
			{
				record.IsProprietor = false;
				shop.Changed = true;
			}
		}

		if (controller is null)
		{
			return;
		}

		shop.AddEmployee(controller);
		shop.SetProprietor(controller, true);
	}

	private static void AssignPropertyProprietor(IEmploymentHost host, ICharacter? controller)
	{
		var controllerId = controller is null ? (long?)null : CharacterInstanceIdentityComparer.IdentityId(controller);
		var proprietors = host.EmploymentContracts
							  .Where(x => x.Role == EmploymentRole.Proprietor &&
										  x.Status is EmploymentStatus.Active or EmploymentStatus.Suspended)
							  .ToList();
		foreach (var contract in proprietors.Where(x => x.Employee.Id != controllerId &&
														x.Duration.DurationType != EmploymentDurationType.Permanent))
		{
			host.Fire(contract, EmploymentTerminationReason.Fired, null);
		}

		if (controller is null)
		{
			return;
		}

		var existing = proprietors.FirstOrDefault(x => x.Employee.Id == controllerId);
		if (existing?.Status == EmploymentStatus.Active || existing?.Duration.DurationType == EmploymentDurationType.Permanent)
		{
			return;
		}

		if (existing is not null)
		{
			host.Fire(existing, EmploymentTerminationReason.Fired, null);
		}

		host.Hire(controller, new EmploymentOffer(
			EmploymentRole.Proprietor,
			new CompensationTerms(null, null, PayCadence.Unpaid, null, PaymentSource.HostCash),
			WorkSchedule.AnyTime,
			EmploymentDuration.Indefinite,
			new PaymentMethod(PaymentMethodKind.Cash),
			EmploymentAuthoritySet.All), null);
	}
}
