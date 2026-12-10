public class Day3 : IDay
{
    public int Day => 3;

    public void Run()
    {
        var input = File.ReadAllLines("Days/Day3/input.txt");

        int part1Result = 0;
        int part2Result = 0;

        int[][] rows = new int[input.Length][];
        for (int i = 0; i < input.Length; i++)
        {
            rows[i] = input[i]
                .Select((ch, i) => (ch, i))
                .Where(x => x.ch == '#')
                .Select(x => x.i)
                .ToArray();

        }

        for (int j = 0; j < rows.Length; j++)
        {
            var row = rows[j];

            for (int i = 0; i < row.Length - 1; i++)
            {

                var current = row[i];

                for (int r = i + 1; r < row.Length; r++)
                {
                    var next = row[r];

                    var distance = next - current;

                    if (j + distance > rows.Length - 1)
                    {
                        continue;
                    }

                    var oppositeCornersRow = rows[j + distance];

                    var closest = oppositeCornersRow.Any(x => x == current);
                    var diagonal = oppositeCornersRow.Any(x => x == next);

                    if (closest && diagonal)
                    {
                        part1Result++;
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
