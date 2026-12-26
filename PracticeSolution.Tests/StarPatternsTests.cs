using PracticeSolution;

namespace PracticeSolution.Tests;

[TestClass]
public class StarPatternsTests
{
    [TestMethod]
    public void LeftTriangle_GrowsByOneStarPerRow() =>
        AssertLines(StarPatterns.LeftTriangle(3), "*", "**", "***");

    [TestMethod]
    public void InvertedLeftTriangle_ShrinksByOneStarPerRow() =>
        AssertLines(StarPatterns.InvertedLeftTriangle(3), "***", "**", "*");

    [TestMethod]
    public void Parallelogram_ShiftsTheSecondHalfOneColumn() =>
        AssertLines(StarPatterns.Parallelogram(2), " * ", "** ", "  ** ", " * ");

    [TestMethod]
    public void Diamond_RepeatsTheWidestRow() =>
        AssertLines(StarPatterns.Diamond(2), " *", "***", "***", " *");

    [TestMethod]
    public void LeftArrow_EndsWithAnEmptyTip() =>
        AssertLines(StarPatterns.LeftArrow(2), " *", "**", " *", "  ");

    [TestMethod]
    [DataRow(0)]
    [DataRow(-3)]
    public void EveryPattern_IsEmptyWhenThereAreNoRows(int rows)
    {
        AssertLines(StarPatterns.LeftTriangle(rows));
        AssertLines(StarPatterns.InvertedLeftTriangle(rows));
        AssertLines(StarPatterns.Parallelogram(rows));
        AssertLines(StarPatterns.Diamond(rows));
        AssertLines(StarPatterns.LeftArrow(rows));
    }

    private static void AssertLines(IEnumerable<string> actual, params string[] expected) =>
        CollectionAssert.AreEqual(expected, actual.ToArray());
}
