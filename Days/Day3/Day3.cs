public class Day3 : IDay
{
    public int Day => 3;

    public void Run()
    {
        var input = File.ReadAllLines("Days/Day3/testInput.txt");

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
        //todo scan # to right. When another # is encountered, see if it has corresponding # in south SE and SW

        for (int j = 0; j < rows.Length; j++)
        {
            var row = rows[j];

            for (int i = 0; i < row.Length - 1; i++)
            {
                //todo need to look through all the remaining ones, not just the first,
                //because a tree might be a part of more than one square
                var current = row[i];
                var next = row[i + 1];

                var distance = next - current;

                if (j + distance > row.Length)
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

        Console.WriteLine("=== Day 3 ===");

        // TODO: solve part 1
        Console.WriteLine($"Part 1: {part1Result}");

        // TODO: solve part 2
        Console.WriteLine($"Part 2: {part2Result}");
    }

    bool IsPossiblePartOfSquare(int[][] array, int row, int col)
    {

        if (row < 0 || row >= array.Length)
        {
            return false;
        }

        if (array[row] == null || col < 0 || col >= array[row].Length)
        {
            return false;
        }

        return true;
    }


}
