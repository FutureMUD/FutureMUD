#nullable enable

using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using MudSharp.Body;
using MudSharp.Body.Grouping;

namespace MudSharp_Unit_Tests;

[TestClass]
public class MedicalOutputRegressionTests
{
	[TestMethod]
	public void DescribeGroups_IgnoresSuccessfulRulesThatMatchedNoBodyparts()
	{
		var thigh = new Mock<IBodypart>();
		var emptyRule = new Mock<IBodypartGroupDescriber>();
		emptyRule.Setup(x => x.Match(It.IsAny<IEnumerable<IBodypart>>()))
		         .Returns(new BodypartGroupResult(true, 100, "head", [], [thigh.Object]));
		var thighRule = new Mock<IBodypartGroupDescriber>();
		thighRule.Setup(x => x.Match(It.IsAny<IEnumerable<IBodypart>>()))
		         .Returns(new BodypartGroupResult(true, 50, "right thigh", [thigh.Object], []));

		var result = BodypartGroupDescriber.DescribeGroups(
			new[] { emptyRule.Object, thighRule.Object },
			new[] { thigh.Object });

		Assert.AreEqual("right thigh", result);
	}
}
