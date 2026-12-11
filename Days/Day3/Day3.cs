using System.Drawing;
using System.Security.Cryptography.X509Certificates;

public class Day3 : IDay
{
    public int Day => 3;

    public void Run()
    {
        var input = File.ReadAllLines("Days/Day3/input.txt");

        int part1Result = 0;
        int part2Result = 0;

        var points = new HashSet<Point>();

        for (int r = 0; r < input.Length; r++)
        {
            for (int c = 0; c < input[r].Length; c++)
            {
                if (input[r][c] == '#')
                {
                    points.Add(new Point(r, c));
                }
            }
        }

        int maxSide = Math.Max(input.Length, input[0].Length);

        foreach (var p1 in points)
        {
            for (int d = 1; d < maxSide; d++)
            {
                var topRight = new Point(p1.X, p1.Y + d);
                var bottomLeft = new Point(p1.X + d, p1.Y);
                var bottomRight = new Point(p1.X + d, p1.Y + d);

                if (points.Contains(topRight) &&
                    points.Contains(bottomLeft) &&
                    points.Contains(bottomRight))
                {
                    part1Result++;
                }
            }
        }

        foreach (var p1 in points)
        {
            foreach (var p2 in points)
            {
                int dx = p2.X - p1.X;
                int dy = p2.Y - p1.Y;

                if (dx > 0 && dy >= 0)
                {
                    var p3 = new Point(p1.X - dy, p1.Y + dx);
                    var p4 = new Point(p2.X - dy, p2.Y + dx);

                    if (points.Contains(p3) && points.Contains(p4))
                    {
                        part2Result++;
                    }
                }
            }
        }


        Console.WriteLine("=== Day 3 ===");

        // TODO: solve part 1
        Console.WriteLine($"Part 1: {part1Result}");

        // TODO: solve part 2
        Console.WriteLine($"Part 2: {part2Result}");
    }

}