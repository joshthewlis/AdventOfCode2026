namespace AdventOfCode2026.Day8;

internal class Day8 : IDay
{
    public object Part1(string[] input)
    {
        var Seed = input[0].Split(' ').Last();
        var Start = int.Parse(input[1].Split(' ').Last());
        var Length = int.Parse(input[2].Split(' ').Last());

        var PasswordString = Seed;
        var index = 1;

        while (PasswordString.Length < Start + Length)
        {
            var Addition = new String(PasswordString.Substring(index - 1, index).Reverse().ToArray());
            Console.WriteLine(String.Join(" - ", PasswordString, Addition));
            PasswordString = String.Concat(PasswordString, Addition);
            index++;
        }

        return PasswordString.Substring(Start-1, Length);
    }

    public object Part2(string[] input)
    {
        var Seed = input[0].Split(' ').Last();
        var Start = long.Parse(input[1].Split(' ').Last());
        var Length = int.Parse(input[2].Split(' ').Last());

        Start += 100000000000000;

        var PasswordString = "";
        for (int i = 0; i < Length; i++)
        {
            PasswordString += GetCharacter(Seed, Start + i - 1);
        }

        return PasswordString;
    }

    private char GetCharacter(string original, long position)
    {
        // Inverse Triangle Numbers
        while (position >= original.Length)
        {
            long relativePosition = position - original.Length;
            long index = (long)((Math.Sqrt(8.0 * relativePosition + 1) - 1) / 2) + 1;
            long previousLength = original.Length + (index * (index - 1) / 2);
            long offset = position - previousLength;
            position = (2 * index - 2) - offset;
        }

        return original[(int)position];
    }
}
