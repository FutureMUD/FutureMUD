using Microsoft.VisualStudio.TestTools.UnitTesting;
using MudSharp.Framework;
using System;

namespace MudSharp_Unit_Tests;

[TestClass]
public class PluralisationTests
{
    [TestMethod]
    public void Pluralise_OffalKeepsItsMassNounForm()
    {
        Assert.AreEqual("offal", "offal".Pluralise());
        Assert.AreEqual("Offal", "Offal".Pluralise());
        Assert.AreEqual("meat offal", "meat offal".Pluralise());
    }

    [TestMethod]
    [DataRow("chalice", "chalices")]
    [DataRow("surplice", "surplices")]
    [DataRow("amice", "amices")]
    [DataRow("pumice", "pumices")]
    [DataRow("woodlouse", "woodlice")]
    [DataRow("dormouse", "dormice")]
    public void Pluralise_DistinguishesRegularNounsFromCompoundsOfLouseAndMouse(string singular, string plural)
    {
        Assert.IsFalse(singular.ContainsPlural());
        Assert.AreEqual(plural, singular.Pluralise());
        Assert.IsTrue(plural.ContainsPlural());
    }

    [TestMethod]
    public void TestIsSingular()
    {
        Assert.IsFalse("tent".ContainsPlural(), "Expected tent to not be a plural");
        Assert.IsTrue("tents".ContainsPlural(), "Expected tents to be a plural");
        Assert.IsFalse("big brown dog".ContainsPlural(), "Expected big brown dog to not be a plural");
        Assert.IsFalse("chartreuse-eyed".ContainsPlural(), "Expected chartreuse-eyed to not be a plural");
        Assert.IsFalse("black afro-haired".ContainsPlural(), "Expected black afro-haired to not be a plural");
        Assert.AreEqual("denarii", "denarius".Pluralise());
    }
}