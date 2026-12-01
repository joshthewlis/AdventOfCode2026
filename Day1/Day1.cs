namespace AdventOfCode2026.Day1;

internal class Day1 : IDay
{

    public object Part1(string[] input) => Solve(input, true);

    public object Part2(string[] input) => Solve(input, false);

    public static int Solve(string[] input, bool descending)
    {
        var groups = input
            .Select(int.Parse)
            .GroupBy(n => n);

        var sorted = descending
            ? groups.OrderByDescending(g => g.Count())
            : groups.OrderBy(g => g.Count());

        return sorted
            .Take(3)
            .Aggregate(1, (product, g) => product * g.Key);
    }

}
