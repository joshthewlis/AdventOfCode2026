
namespace AdventOfCode2026.Day6;

internal class Day6 : IDay
{
    private Dictionary<int, HashSet<int>> Connections = new();

    public object Part1(string[] input)
    {
        ParseInput(input);

        var corners = GetCorners();

        return GetDistances(corners)
            .MaxBy(x => x.Value).Key;
    }

    public object Part2(string[] input)
    {
        ParseInput(input);

        var corners = GetCorners();

        int cornerA = corners.First();
        var distancesA = GetDistances([cornerA]);

        // Find an adjacent corner rather than the opposite corner.
        int cornerB = corners
            .Where(x => x != cornerA)
            .MinBy(x => distancesA[x]);

        var distancesB = GetDistances([cornerB]);

        int width = distancesA[cornerB];

        (int x, int y) GetPosition(int id)
        {
            int a = distancesA[id];
            int b = distancesB[id];

            int x = (a - b + width) / 2;
            int y = a - x;

            return (x, y);
        }

        var p1 = GetPosition(1);
        var p2 = GetPosition(2);
        var p3 = GetPosition(3);
        var target = GetPosition(2026);

        // Test all eight possible grid orientations.
        for (int orientation = 0; orientation < 8; orientation++)
        {
            var a = Transform(p1, orientation);
            var b = Transform(p2, orientation);
            var c = Transform(p3, orientation);

            int offsetX = 47 - a.x;
            int offsetY = 30 - a.y;

            if (b.x + offsetX != 29 || b.y + offsetY != 59)
                continue;

            if (c.x + offsetX != 56 || c.y + offsetY != 35)
                continue;

            var result = Transform(target, orientation);

            return $"{result.x + offsetX},{result.y + offsetY}";
        }

        throw new Exception("No valid orientation found.");
    }

    private void ParseInput(string[] input)
    {
        Connections.Clear();

        foreach (var line in input)
        {
            var parts = line.Split('-');
            int left = int.Parse(parts[0]);

            var rightSeparated = parts[1]
                .Split(',')
                .Select(int.Parse);

            foreach (var right in rightSeparated)
            {
                if (!Connections.ContainsKey(left))
                    Connections[left] = new HashSet<int>();

                if (!Connections.ContainsKey(right))
                    Connections[right] = new HashSet<int>();

                Connections[left].Add(right);
                Connections[right].Add(left);
            }
        }
    }

    private int[] GetCorners()
    {
        return Connections
            .Where(x => x.Value.Count == 2)
            .Select(x => x.Key)
            .ToArray();
    }

    private Dictionary<int, int> GetDistances(IEnumerable<int> startNodes)
    {
        Dictionary<int, int> distances = new();
        Queue<int> queue = new();

        foreach (var node in startNodes)
        {
            distances[node] = 0;
            queue.Enqueue(node);
        }

        while (queue.Count > 0)
        {
            int current = queue.Dequeue();

            foreach (var node in Connections[current])
            {
                if (distances.ContainsKey(node))
                    continue;

                distances[node] = distances[current] + 1;
                queue.Enqueue(node);
            }
        }

        return distances;
    }

    private static (int x, int y) Transform((int x, int y) p, int orientation)
    {
        return orientation switch
        {
            0 => (p.x, p.y),
            1 => (-p.y, p.x),
            2 => (-p.x, -p.y),
            3 => (p.y, -p.x),
            4 => (-p.x, p.y),
            5 => (p.x, -p.y),
            6 => (p.y, p.x),
            7 => (-p.y, -p.x),
            _ => throw new ArgumentOutOfRangeException()
        };
    }
/*
    private Dictionary<int, HashSet<int>> Connections = new();
    private Dictionary<int, int> DistanceFromCorner = new();

    public object Part1(string[] input)
    {
        foreach (var line in input)
        {
            var parts = line.Split('-');
            var left = int.Parse(parts[0]);
            var rightSeparated = parts[1].Split(',').Select(x => int.Parse(x));

            foreach (var right in rightSeparated)
            {
                if (!Connections.ContainsKey(left))
                    Connections[left] = new HashSet<int>();
                Connections[left].Add(right);

                if (!Connections.ContainsKey(right))
                    Connections[right] = new HashSet<int>();
                Connections[right].Add(left);
            }
        }

        foreach (var corner in Connections.Where(x => x.Value.Count() == 2))
        {
            CalculateDistanceFromCorner(corner.Key, 0);
        }

        foreach (var val in DistanceFromCorner.OrderByDescending(x => x.Value))
            Console.WriteLine(val.Key + " - " + val.Value);

        return DistanceFromCorner.MaxBy(x => x.Value);
    }

    public object Part2(string[] input)
    {
        // Ensure Connections has been populated from the input.

        var distances = GetDistances(2026);

        int d1 = distances[1];
        int d2 = distances[2];
        int d3 = distances[3];

        var matches = new List<(int x, int y)>();

        for (int x = 47 - d1; x <= 47 + d1; x++)
        {
            for (int y = 30 - d1; y <= 30 + d1; y++)
            {
                if (ManhattanDistance(x, y, 47, 30) != d1)
                    continue;

                if (ManhattanDistance(x, y, 29, 59) != d2)
                    continue;

                if (ManhattanDistance(x, y, 56, 35) != d3)
                    continue;

                matches.Add((x, y));
            }
        }

        var result = matches.Single();

        return $"{result.x},{result.y}";
    }

    private void CalculateDistanceFromCorner(int id, int distance)
    {
        if (DistanceFromCorner.TryAdd(id, distance) == false)
        {
            if (distance >= DistanceFromCorner[id])
                return;

            DistanceFromCorner[id] = distance;
        }

        foreach (var node in Connections[id])
            CalculateDistanceFromCorner(node, distance + 1);
    }

    private static int ManhattanDistance(int x1, int y1, int x2, int y2)
    {
        return Math.Abs(x2 - x1) + Math.Abs(y2 - y1);
    }

    private Dictionary<int, int> GetDistances(int startNode)
    {
        Dictionary<int, int> distances = new()
        {
            { startNode, 0 }
        };

        Queue<int> queue = new();
        queue.Enqueue(startNode);

        while (queue.Count > 0)
        {
            int current = queue.Dequeue();

            foreach (var node in Connections[current])
            {
                if (distances.ContainsKey(node))
                    continue;

                distances[node] = distances[current] + 1;
                queue.Enqueue(node);
            }
        }

        return distances;
    }
*/
}
