namespace PracticeSolution;

/// <summary>
/// Builds the star patterns as lines of text. Nothing here touches the console,
/// so every pattern can be tested on its own.
/// </summary>
public static class StarPatterns
{
    /// <summary>1, 2, 3 ... stars, aligned to the left.</summary>
    public static IEnumerable<string> LeftTriangle(int rows) =>
        Ascending(rows).Select(row => Line(0, row));

    /// <summary>The left triangle upside down.</summary>
    public static IEnumerable<string> InvertedLeftTriangle(int rows) =>
        Descending(rows).Select(row => Line(0, row));

    /// <summary>A right-aligned triangle, followed by the same triangle upside down and one column over.</summary>
    public static IEnumerable<string> Parallelogram(int rows) =>
        Ascending(rows).Select(row => Line(rows - row, row) + " ")
            .Concat(Descending(rows).Select(row => Line(row, row) + " "));

    /// <summary>A pyramid with its mirror image underneath. The widest row appears twice.</summary>
    public static IEnumerable<string> Diamond(int rows) =>
        Ascending(rows).Concat(Descending(rows)).Select(row => Line(rows - row, 2 * row - 1));

    /// <summary>An arrow head pointing left.</summary>
    public static IEnumerable<string> LeftArrow(int rows) =>
        Ascending(rows).Select(row => Line(rows - row, row))
            .Concat(Descending(rows).Select(row => Line(rows - row + 1, row - 1)));

    private static IEnumerable<int> Ascending(int rows) => Enumerable.Range(1, Math.Max(rows, 0));

    private static IEnumerable<int> Descending(int rows) => Ascending(rows).Reverse();

    private static string Line(int spaces, int stars) => new string(' ', spaces) + new string('*', stars);
}
