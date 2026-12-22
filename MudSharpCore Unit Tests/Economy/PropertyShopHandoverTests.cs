#nullable enable

using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Character;
using MudSharp.Economy;
using MudSharp.Economy.Employment;
using MudSharp.Economy.Property;

namespace MudSharp_Unit_Tests;

[TestClass]
public class PropertyShopHandoverTests
{
	private static ICharacter Actor(long id)
	{
		var actor = new Mock<ICharacter>();
		actor.SetupGet(x => x.Id).Returns(id);
		return actor.Object;
	}

	private static IEmploymentContract Contract(ICharacter actor, EmploymentRole role,
		EmploymentDurationType duration = EmploymentDurationType.Indefinite,
		EmploymentStatus status = EmploymentStatus.Active)
	{
		var contract = new Mock<IEmploymentContract>();
		contract.SetupGet(x => x.Employee).Returns(actor);
		contract.SetupGet(x => x.Role).Returns(role);
		contract.SetupGet(x => x.Duration).Returns(new EmploymentDuration(duration));
		contract.SetupGet(x => x.Status).Returns(status);
		return contract.Object;
	}

	[TestMethod]
	public void NewTenant_ReceivesAnUnpaidProprietorContractAndNoSecondContractOnReclaim()
	{
		var shop = new Mock<IShop>();
		var actor = Actor(36);
		var contract = Contract(actor, EmploymentRole.Proprietor);
		shop.SetupGet(x => x.EmploymentContracts).Returns([]);
		Property.TransferShopProprietorship(shop.Object, actor);
		shop.SetupGet(x => x.EmploymentContracts).Returns([contract]);
		Property.TransferShopProprietorship(shop.Object, actor);
		shop.Verify(x => x.Hire(actor, It.Is<EmploymentOffer>(offer =>
			offer.Role == EmploymentRole.Proprietor && offer.Duration == EmploymentDuration.Indefinite &&
			offer.Compensation.Cadence == PayCadence.Unpaid && offer.Authority == EmploymentAuthoritySet.All),
			null), Times.Once);
		shop.Verify(x => x.Fire(It.IsAny<IEmploymentContract>(), It.IsAny<EmploymentTerminationReason>(), null), Times.Never);
	}

	[TestMethod]
	public void Sale_ReplacesPreviousProprietorAndPreservesWorkersAndPermanentAssignments()
	{
		var shop = new Mock<IShop>();
		var actor = Actor(41);
		var old = Contract(Actor(39), EmploymentRole.Proprietor);
		var worker = Contract(Actor(40), EmploymentRole.Employee);
		var permanent = Contract(Actor(12), EmploymentRole.Proprietor, EmploymentDurationType.Permanent);
		shop.SetupGet(x => x.EmploymentContracts).Returns([old, worker, permanent]);
		Property.TransferShopProprietorship(shop.Object, actor);
		shop.Verify(x => x.Fire(old, EmploymentTerminationReason.Fired, null), Times.Once);
		shop.Verify(x => x.Fire(It.IsAny<IEmploymentContract>(), It.IsAny<EmploymentTerminationReason>(), null), Times.Once);
		shop.Verify(x => x.Hire(actor, It.IsAny<EmploymentOffer>(), null), Times.Once);
		shop.Verify(x => x.ClearEmployees(), Times.Never);
	}

	[TestMethod]
	public void LeaseEndsWithInstitutionalOwner_RevokesTenantWithoutAssigningAnIndividual()
	{
		var shop = new Mock<IShop>();
		var old = Contract(Actor(39), EmploymentRole.Proprietor, status: EmploymentStatus.Suspended);
		var employee = Contract(Actor(12), EmploymentRole.Employee);
		shop.SetupGet(x => x.EmploymentContracts).Returns([old, employee]);
		Property.TransferShopProprietorship(shop.Object, null);
		shop.Verify(x => x.Fire(old, EmploymentTerminationReason.Fired, null), Times.Once);
		shop.Verify(x => x.Hire(It.IsAny<ICharacter>(), It.IsAny<EmploymentOffer>(), null), Times.Never);
		shop.Verify(x => x.Fire(employee, It.IsAny<EmploymentTerminationReason>(), null), Times.Never);
	}
}
