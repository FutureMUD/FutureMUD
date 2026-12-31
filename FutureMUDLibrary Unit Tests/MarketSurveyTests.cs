#nullable enable
using System.Xml.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using MudSharp.Economy;
using MudSharp.RPG.Checks;

namespace MudSharp_Unit_Tests;

[TestClass]
public class MarketSurveyTests
{
	[TestMethod]
	public void Xml_AncientStamp_RoundTripsItsOriginalStageAndClocks()
	{
		var survey = new MarketSurvey(12, 5, 3, -1023344, Difficulty.ExtremelyHard);
		Assert.IsTrue(MarketSurvey.TryParse(XElement.Parse(survey.ToXml().ToString()), out var result));
		Assert.AreEqual(survey, result);
	}

	[TestMethod]
	[DataRow("clock", "0")]
	[DataRow("market", "-7")]
	[DataRow("calendar", "n/a")]
	[DataRow("ticks", "18446744073709551615")]
	[DataRow("version", "2")]
	[DataRow("stage", "11")]
	[DataRow("stage", "-1")]
	[DataRow("stage", "1.5")]
	public void TryParse_BadPayload_DoesNotBecomeFreshKnowledge(string key, string value)
	{
		var xml = new MarketSurvey(12, 5, 3, 0, Difficulty.Automatic).ToXml();
		xml.SetAttributeValue(key, value);
		Assert.IsFalse(MarketSurvey.TryParse(xml, out var survey));
		Assert.IsFalse(survey.IsValid);
		xml.Attribute(key)!.Remove();
		Assert.IsFalse(MarketSurvey.TryParse(xml, out _));
	}
}
