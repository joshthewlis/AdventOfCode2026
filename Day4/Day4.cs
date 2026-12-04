namespace AdventOfCode2026.Day4;

internal class Day4 : IDay
{
    public object Part1(string[] input)
    {
        List<int> patternLengths = new List<int>();

        foreach(var line in input)
        {
            for(int i = 1; i <= line.Length; i++)
            {
                if(IsValidPattern(line.Substring(0, i).ToCharArray(), line))
                {
                    patternLengths.Add(i);
                    break;
                }
            }
        }

        return patternLengths.Sum();
    }

    public object Part2(string[] input)
    {
        return Part1([string.Join("", input)]);
    }

    private bool IsValidPattern(char[] pattern, string input)
    {
        for(int c = pattern.Length; c < input.Length; c++)
        {
            if (input[c] == '?')
                continue;

            int index = c % pattern.Length;

            if (pattern[index] == '?')
                pattern[index] = input[c];

            if (input[c] != pattern[index])
                return false;
        }

        return true;
    }

}
