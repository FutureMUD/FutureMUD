using Microsoft.VisualStudio.TestTools.UnitTesting;
using MudSharp.Framework;
using System;

namespace MudSharp_Unit_Tests;

[TestClass]
public class PluralisationTests
{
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