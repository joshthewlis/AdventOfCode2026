using AdventOfCode2026;
using System.Reflection;
using System.Diagnostics;

var days = Assembly.GetExecutingAssembly().GetTypes()
    .Where(
        t => typeof(IDay).IsAssignableFrom(t)
        && !t.IsInterface
        && !t.IsAbstract
    ).ToDictionary(t => t.Name, t => t);

while (true)
{
    Console.Write("Enter day (0 to exit): ");

    if (!int.TryParse(Console.ReadLine(), out int day))
    {
        Console.WriteLine("Invalid day.");
        continue;
    }

    if (day == 0)
        break;

    if (!days.TryGetValue($"Day{day}", out var dayType))
    {
        Console.WriteLine($"Day {day} is not implemented.");
        continue;
    }

    Console.Write("Use example input? (y/N): ");
    bool example = Console.ReadLine()?.ToLower() == "y";

    var solution = (IDay)Activator.CreateInstance(dayType)!;

    Console.WriteLine($"\n--- Day {day} ---");

    RunPart(day, 1, example, solution.Part1);
    RunPart(day, 2, example, solution.Part2);

    Console.WriteLine();
}

static void RunPart(int day, int part, bool example, Func<string[], object> action)
{
    var filename = example
        ? $"example.part{part}.txt"
        : $"part{part}.txt";

    var path = Path.Combine(
        AppContext.BaseDirectory,
        $"Day{day}",
        filename
    );

    // Fall back to part 1 file if part 2 doesn't exist.
    if (part == 2 && !File.Exists(path))
    {
        path = Path.Combine(
            AppContext.BaseDirectory,
            $"Day{day}",
            filename.Replace("part2", "part1")
        );
    }

    if (!File.Exists(path))
    {
        Console.WriteLine($"Part {part}: Input not found.");
        return;
    }

    try
    {
        var input = File.ReadAllLines(path);

        var timer = Stopwatch.StartNew();
        var result = action(input);
        timer.Stop();

        Console.Write($"Part {part}: ");

        Console.ForegroundColor = ConsoleColor.Green;
        Console.Write(result);
        Console.ResetColor();

        Console.WriteLine(
            $" ({timer.Elapsed.TotalMilliseconds:F3}ms)"
        );
    }
    catch (NotImplementedException)
    {
        Console.WriteLine($"Part {part}: Not implemented.");
    }
    catch (Exception ex)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"Part {part}: {ex.Message}");
        Console.ResetColor();
    }
}