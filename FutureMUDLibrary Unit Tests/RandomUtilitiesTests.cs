using Microsoft.VisualStudio.TestTools.UnitTesting;
using MudSharp.Framework;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MudSharp_Unit_Tests;

[TestClass]
public class RandomUtilitiesTests
{
    private IDisposable _randomScope;

    [TestInitialize]
    public void Init() => _randomScope = Constants.PushRandom(new Random(1));

    [TestCleanup]
    public void Cleanup() => _randomScope.Dispose();

    private static List<T> PickRandomExpected<T>(IList<T> source, int picks, int seed)
    {
        Random rnd = new(seed);
        HashSet<T> items = new();
        while (picks > 0)
        {
            if (items.Add(source[rnd.Next(source.Count)]))
            {
                picks--;
            }
        }
        return items.ToList();
    }

    private static List<T> TakeRandomExpected<T>(IEnumerable<T> source, int picks, Func<T, double> weightSelector, int seed)
    {
        if (picks < 1)
        {
            return new List<T>();
        }

        Random rnd = new(seed);
        List<(T Value, double Weight)> choices = source.Select(x => (Value: x, Weight: weightSelector(x))).ToList();
        if (choices.Count <= picks)
        {
            return choices.Select(x => x.Value).ToList();
        }

        double sum = choices.Sum(x => x.Weight);
        int len = choices.Count;
        List<T> results = new(picks);
        while (picks > 0)
        {
            double roll = rnd.NextDouble() * sum;
            for (int i = 0; i < len; i++)
            {
                if (choices[i].Weight <= 0)
                {
                    continue;
                }

                if ((roll -= choices[i].Weight) <= 0.0)
                {
                    (T value, double weight) = choices[i];
                    results.Add(value);
                    choices.RemoveAt(i);
                    len--;
                    sum -= weight;
                    break;
                }
            }
            picks--;
        }

        return results;
    }

    [TestMethod]
    public void Shuffle_RearrangesElementsButPreservesContents()
    {
        List<int> data = Enumerable.Range(1, 50).ToList();
        List<int> shuffled = data.Shuffle().ToList();
        CollectionAssert.AreEquivalent(data, shuffled);
        CollectionAssert.AreNotEqual(data, shuffled);
    }

    [TestMethod]
    public void PickRandom_SelectsUniqueItemsAndValidatesCounts()
    {
        List<int> data = Enumerable.Range(1, 5).ToList();
        List<int> result = data.PickRandom(3).ToList();
        Assert.AreEqual(3, result.Count);
        Assert.AreEqual(3, result.Distinct().Count());
        List<int> expected = PickRandomExpected(data, 3, 1).OrderBy(x => x).ToList();
        List<int> actual = result.OrderBy(x => x).ToList();
        CollectionAssert.AreEqual(expected, actual);

        Assert.ThrowsExactly<ArgumentException>(() => data.PickRandom(6));
        Assert.ThrowsExactly<ArgumentException>(() => data.PickRandom(0));
    }

    [TestMethod]
    public void PickUpToRandom_SelectsUpToCountAndValidates()
    {
        List<int> data = Enumerable.Range(1, 5).ToList();
        List<int> result = data.PickUpToRandom(3).ToList();
        Assert.AreEqual(3, result.Count);
        Assert.AreEqual(3, result.Distinct().Count());

        List<int> all = data.PickUpToRandom(10).ToList();
        CollectionAssert.AreEquivalent(data, all);

        Assert.ThrowsExactly<ArgumentException>(() => data.PickUpToRandom(0));
    }

    [TestMethod]
    public void TakeRandom_HonoursWeightsAndPickCounts()
    {
        (string, double)[] data = new[] { ("A", 1.0), ("B", 2.0), ("C", 3.0) };
        List<(string, double)> result = data.TakeRandom(2, x => x.Item2).ToList();
        Assert.AreEqual(2, result.Count);
        Assert.AreEqual(2, result.Distinct().Count());
        List<(string, double)> expected = TakeRandomExpected(data, 2, x => x.Item2, 1);
        CollectionAssert.AreEqual(expected, result);

        IEnumerable<(string, double)> empty = data.TakeRandom(0, x => x.Item2);
        Assert.IsFalse(empty.Any());
    }

    [TestMethod]
    public void GetRandomElement_ReturnsItemFromSource()
    {
        List<int> data = new()
        { 1, 2, 3 };
        int value = data.GetRandomElement();
        Assert.IsTrue(data.Contains(value));
    }

    [TestMethod]
    [DataRow(false)]
    [DataRow(true)]
    public void RandomNormal_AppliesLocationAndScaleToTheSameDraw(bool skewed)
    {
        double Draw(double mean, double deviation) => skewed
            ? RandomUtilities.RandomNormal(mean, deviation, 0.5)
            : RandomUtilities.RandomNormal(mean, deviation);

        var standard = Draw(0, 1);
        using var scope = Constants.PushRandom(new Random(1));
        Assert.AreEqual(10 + 2 * standard, Draw(10, 2), 1e-10);
    }

    [TestMethod]
    public void RandomNormalOverRange_UsesMidpointAndEighthOfSpan()
    {
        var expected = RandomUtilities.RandomNormal(15, 1.25);
        using var scope = Constants.PushRandom(new Random(1));
        Assert.AreEqual(expected, RandomUtilities.RandomNormalOverRange(10, 20), 1e-10);
    }
}
