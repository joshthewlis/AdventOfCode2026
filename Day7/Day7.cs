using System.Runtime.CompilerServices;

namespace AdventOfCode2026.Day7;

internal class Day7 : IDay
{
    
    private Dictionary<string, Position> Positions = new();

    public object Part1(string[] input)
    {
        Positions = ParseInput(input);

        var Shovel = Positions["SHOVEL"];

        return ResolvePosition(Shovel);
    }

    public object Part2(string[] input)
    {
        var instructions = ParseInstructions(input);

        var names = instructions
            .SelectMany(x => new[]
            {
            x.Name,
            x.Position.PointA,
            x.Position.PointB
            })
            .OfType<string>()
            .Distinct()
            .ToArray();

        var lookup = names
            .Select((name, index) => (name, index))
            .ToDictionary(x => x.name, x => x.index);

        int rows = instructions.Count;
        int cols = names.Length;

        double[,] matrix = new double[rows, cols + 2];

        for (int r = 0; r < rows; r++)
        {
            var (name, position) = instructions[r];

            int p = lookup[name];

            switch (position.Type)
            {
                case PositionType.AT:
                    matrix[r, p] = 1;
                    matrix[r, cols] = position.X;
                    matrix[r, cols + 1] = position.Y;
                    break;

                case PositionType.FROM:
                    matrix[r, p] += 1;
                    matrix[r, lookup[position.PointA!]] -= 1;
                    matrix[r, cols] = position.X;
                    matrix[r, cols + 1] = position.Y;
                    break;

                case PositionType.BETWEEN:
                    matrix[r, p] += 2;
                    matrix[r, lookup[position.PointA!]] -= 1;
                    matrix[r, lookup[position.PointB!]] -= 1;
                    break;
            }
        }

        var pivots = ReduceMatrix(matrix, rows, cols);

        int target = lookup["X"];

        if (!pivots.TryGetValue(target, out int row))
            throw new Exception("X cannot be resolved.");

        for (int c = 0; c < cols; c++)
        {
            if (c != target && Math.Abs(matrix[row, c]) > 1e-9)
                throw new Exception("X is not uniquely determined.");
        }

        return (
            (int)Math.Round(matrix[row, cols]),
            (int)Math.Round(matrix[row, cols + 1])
        );
    }


    private (int x, int y) ResolvePosition(Position position)
    {
        var PosX = 0;
        var PosY = 0;

        (int x, int y) PosA;
        (int x, int y) PosB;

        switch (position.Type)
        {
            case PositionType.AT:
                PosX = position.X;
                PosY = position.Y;
                break;
            case PositionType.BETWEEN:
                PosA = ResolvePosition(Positions[position.PointA!]);
                PosB = ResolvePosition(Positions[position.PointB!]);

                PosX = (PosA.x + PosB.x) / 2;
                PosY = (PosA.y + PosB.y) / 2;
                break;
            case PositionType.FROM:
                PosA = ResolvePosition(Positions[position.PointA!]);

                PosX = PosA.x + position.X;
                PosY = PosA.y + position.Y;
                break;
        }

        return (PosX, PosY);
    }
    private List<(string Name, Position Position)> ParseInstructions(string[] input)
    {
        var instructions = new List<(string Name, Position Position)>();

        foreach (var line in input)
        {
            var parts = line.Split(' ');
            var name = parts[0];

            var position = parts[2] switch
            {
                "at" => new Position
                {
                    Type = PositionType.AT,
                    X = int.Parse(parts[3].Split(',')[0]),
                    Y = int.Parse(parts[3].Split(',')[1])
                },

                "between" => new Position
                {
                    Type = PositionType.BETWEEN,
                    PointA = parts[3],
                    PointB = parts[5]
                },

                _ => new Position
                {
                    Type = PositionType.FROM,
                    X = int.Parse(parts[2].Split(',')[0]),
                    Y = int.Parse(parts[2].Split(',')[1]),
                    PointA = parts[4]
                }
            };

            instructions.Add((name, position));
        }

        return instructions;
    }

    private static Dictionary<int, int> ReduceMatrix(double[,] matrix, int rows, int cols)
    {
        const double epsilon = 1e-9;

        Dictionary<int, int> pivots = new();

        int row = 0;

        for (int col = 0; col < cols && row < rows; col++)
        {
            int pivot = row;

            // Find the strongest available pivot.
            for (int r = row + 1; r < rows; r++)
            {
                if (Math.Abs(matrix[r, col]) >
                    Math.Abs(matrix[pivot, col]))
                {
                    pivot = r;
                }
            }

            if (Math.Abs(matrix[pivot, col]) < epsilon)
                continue;

            // Swap the current row with the pivot row.
            for (int c = 0; c < cols + 2; c++)
            {
                (matrix[row, c], matrix[pivot, c]) =
                    (matrix[pivot, c], matrix[row, c]);
            }

            // Normalise the pivot to 1.
            double divisor = matrix[row, col];

            for (int c = col; c < cols + 2; c++)
                matrix[row, c] /= divisor;

            // Eliminate this variable from every other row.
            for (int r = 0; r < rows; r++)
            {
                if (r == row)
                    continue;

                double factor = matrix[r, col];

                if (Math.Abs(factor) < epsilon)
                    continue;

                for (int c = col; c < cols + 2; c++)
                    matrix[r, c] -= factor * matrix[row, c];
            }

            pivots[col] = row;
            row++;
        }

        return pivots;
    }

    private Dictionary<string, Position> ParseInput(string[] input)
    {
        Dictionary<string, Position> dictionary = new();

        foreach (var line in input)
        {
            var parts = line.Split(' ');
            var name = parts[0];

            dictionary[name] = parts[2] switch
            {
                "at" => new Position
                {
                    Type = PositionType.AT,
                    X = int.Parse(parts[3].Split(',')[0]),
                    Y = int.Parse(parts[3].Split(',')[1])
                },

                "between" => new Position
                {
                    Type = PositionType.BETWEEN,
                    PointA = parts[3],
                    PointB = parts[5]
                },

                _ => new Position
                {
                    Type = PositionType.FROM,
                    X = int.Parse(parts[2].Split(',')[0]),
                    Y = int.Parse(parts[2].Split(',')[1]),
                    PointA = parts[4]
                }
            };
        }

        return dictionary;
    }

    private class Position
    {
        public int X { get; set; }
        public int Y { get; set; }

        public PositionType Type { get; set; }

        public string? PointA { get; set; }
        public string? PointB { get; set; }
    }

    private enum PositionType
    {
        AT,
        FROM,
        BETWEEN
    }

}
