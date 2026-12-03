using System.Web;

namespace AdventOfCode2026.Day3;

internal class Day3 : IDay
{

    private string[]? _input;
    private int _rows;
    private int _cols;

    public object Part1(string[] input)
    {
        long squareCount = 0;

        _input = input;
        _rows = input.Length;
        _cols = input[0].Length;

        for (int r = 0; r < _rows - 1; r++)
        {
            for (int c = 0; c < _cols - 1; c++)
            {
                if(input[r][c] == '#')
                {
                    for(int i = c+1; i < _cols; i++)
                    {
                        if (input[r][i] == '#')
                        {
                            int dx = i - c;

                            if (r + dx > _rows - 1)
                                break;

                            var p3 = (x: r + dx, y: c);
                            var p4 = (x: r + dx, y: i);

                            if (IsTree(p3.x, p3.y) && IsTree(p4.x, p4.y))
                            {
                                squareCount++;
                            }
                        }
                    }
                }
            }
        }

        return squareCount;
    }

    public object Part2(string[] input)
    {
        var trees = CollectTrees(input);

        int squareCount = 0;

        foreach (var p1 in trees)
        {
            foreach (var p2 in trees)
            {
                if (p1 == p2)
                    continue;

                int dx = p2.x - p1.x;
                int dy = p2.y - p1.y;

                var p3 = (x: p1.x - dy, y: p1.y + dx);
                var p4 = (x: p2.x - dy, y: p2.y + dx);

                if (IsTree(p3.x, p3.y) && IsTree(p4.x, p4.y))
                    squareCount++;
            }
        }

        return squareCount / 4;
    }

    private List<(int x, int y)> CollectTrees(string[] input)
    {
        _input = input;
        _rows = input.Length;
        _cols = input[0].Length;

        var trees = new List<(int x, int y)>();

        for (int r = 0; r < _rows; r++)
        {
            for (int c = 0; c < _cols; c++)
            {
                if (input[r][c] == '#')
                    trees.Add((c, r));
            }
        }

        return trees;
    }

    private bool IsTree(int x, int y)
    {
        return x >= 0 && x < _cols &&
               y >= 0 && y < _rows &&
               _input?[y][x] == '#';
    }

}
