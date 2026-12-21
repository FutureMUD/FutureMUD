using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text.Json;
using System.Text.Json.Nodes;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Character;
using MudSharp.Economy.Employment;

#nullable enable

namespace MudSharp_Unit_Tests.Economy.Employment;

[TestClass]
public class EmploymentOpeningRequirementsTests
{
	[TestMethod]
	public void Matcher_RequiresEverySkillMinimumAndKnowledge()
	{
		var opening = new Mock<IJobOpening>();
		opening.SetupGet(x => x.Role).Returns(EmploymentRole.Employee);
		opening.SetupGet(x => x.Requirements).Returns(new JobRequirementSet(
			[new SkillRequirement("Carpentry", 25)], [new KnowledgeRequirement("Joinery")], [], []));
		opening.SetupGet(x => x.Compensation).Returns(new CompensationTerms(null, null, PayCadence.Unpaid, null, PaymentSource.HostCash));
		opening.SetupGet(x => x.PaymentMethod).Returns(new PaymentMethod(PaymentMethodKind.Cash));
		var profile = new EmploymentCandidateProfile(Mock.Of<ICharacter>(), 0,
			new Dictionary<string, double> { ["carpentry"] = 24 }, new HashSet<string> { "joinery" },
			new HashSet<EmploymentAICapability>(), new HashSet<string>(), [PaymentMethodKind.Cash]);

		Assert.IsFalse(EmploymentCandidateMatcher.IsMatch(opening.Object, profile, out _));
		profile = profile with { Skills = new Dictionary<string, double> { ["carpentry"] = 25 } };
		Assert.IsTrue(EmploymentCandidateMatcher.IsMatch(opening.Object, profile, out var reason), reason);
		profile = profile with { Knowledges = new HashSet<string>() };
		Assert.IsFalse(EmploymentCandidateMatcher.IsMatch(opening.Object, profile, out _));
	}

	[TestMethod]
	public void ScheduledOpeningPayload_PreservesNamedCraftAndOtherRequirements()
	{
		var requirements = new JobRequirementSet([new SkillRequirement("Carpentry", 25)],
			[new KnowledgeRequirement("Joinery")], [new AICapabilityRequirement(EmploymentAICapability.CanCraft)],
			[new TagRequirement("artisan")]) { Crafts = [new CraftRequirement(123)] };
		var definition = new JobOpeningDefinition(EmploymentRole.Crafter, requirements,
			new CompensationTerms(null, null, PayCadence.Unpaid, null, PaymentSource.HostCash),
			WorkSchedule.AnyTime, EmploymentDuration.Indefinite, 1, true,
			new PaymentMethod(PaymentMethodKind.Cash), new EmploymentAuthoritySet(EmploymentAuthority.None));
		var flags = BindingFlags.NonPublic | BindingFlags.Static;
		var store = typeof(EmploymentPersistenceStore);
		var payload = store.GetMethod("FromJobOpeningDefinition", flags)!.Invoke(null, [definition])!;
		var requirementPayload = payload.GetType().GetProperty("Requirements")!.GetValue(payload)!;
		var json = JsonSerializer.SerializeToNode(requirementPayload)!.AsObject();
		JobRequirementSet Reload() => (JobRequirementSet)store.GetMethod("ToJobRequirements", flags)!
			.Invoke(null, [json.Deserialize(requirementPayload.GetType())])!;
		var restored = Reload();
		Assert.AreEqual(123L, restored.Crafts.Single().CraftId);
		Assert.AreEqual(25.0, restored.Skills.Single().MinimumValue);
		Assert.AreEqual("Joinery", restored.Knowledges.Single().KnowledgeName);
		Assert.AreEqual("artisan", restored.Tags.Single().TagName);
		Assert.AreEqual(EmploymentAICapability.CanCraft, restored.Capabilities.Single().Capability);
		Assert.IsTrue(json.Remove("Crafts"));
		var legacy = Reload();
		Assert.IsEmpty(legacy.Crafts);
		Assert.AreEqual("Carpentry", legacy.Skills.Single().SkillName);
	}
}
