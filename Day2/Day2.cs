namespace AdventOfCode2026.Day2;

internal class Day2 : IDay
{

    private const string Pattern = "roygbv";
    private const string ReversePattern = "rvbgyo";

    public object Part1(string[] input)
    {
        return CalculateDistance(input.First());
    }

    public object Part2(string[] input)
    {
        var ordered = input.First()
            .OrderBy(c => ReversePattern.IndexOf(c));

        return CalculateDistance(ordered);
    }

    public static int CalculateDistance(IEnumerable<char> input)
    {
        int position = 0;
        int previous = 0;

        foreach (var c in input)
        {
            int current = Pattern.IndexOf(c);
            int steps = (current - previous + 5) % 6 + 1;

            position += steps;
            previous = current;
        }

        return position;
    }

}
