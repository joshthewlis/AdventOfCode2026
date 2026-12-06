namespace AdventOfCode2026.Day5;

internal class Day5 : IDay
{


    public object Part1(string[] input)
    {
        HashSet<int> values = new HashSet<int> { 0 };
        var buttons = ParseInput(input.First());

        for (int i = 0; i < 3; i++)
        {
            HashSet<int> newValues = new HashSet<int>();
            foreach (var value in values)
                foreach (var button in buttons)
                    newValues.Add(PressButton(value, button));

            values.UnionWith(newValues);
        }

        return values.Sum();
    }

    public object Part2(string[] input)
    {
        HashSet<int> values = new HashSet<int> { 0 };
        var buttons = ParseInput(input.First());

        while(true)
        {
            HashSet<int> newValues = new HashSet<int>();
            foreach (var value in values)
                foreach (var button in buttons)
                    newValues.Add(PressButton(value, button));

            newValues.ExceptWith(values);

            if (newValues.Count == 0)
                break;

            values.UnionWith(newValues);
        }

        return values.Sum();
    }

    private string[] ParseInput(string input)
    {
        return input
            .Split(' ', StringSplitOptions.RemoveEmptyEntries)
            .Select(x => x.Trim('[', ']'))
            .ToArray();
    }

    private int PressButton(int value, string button)
    {
        var val = button switch
        {
            "oct" => ConvertToOctal(value),
            "bksp" => value / 10,
            _ when button.Contains("->") => ReplaceDigits(value, button),
            _ when button.StartsWith('*') => value * int.Parse(button[1..]),
            _ when button.StartsWith('/') => value / int.Parse(button[1..]),
            _ => int.Parse($"{value}{button}")
        };

        if (val > 9999)
            return value;

        return val;
    }

    private int ConvertToOctal(int value)
    {
        return int.Parse(Convert.ToString(value, 8));
    }

    private int ReplaceDigits(int value, string button)
    {
        var parts = button.Split("->");
        var oldDigit = parts[0];
        var newDigit = parts[1];
        return int.Parse(value.ToString().Replace(oldDigit, newDigit));
    }

}
