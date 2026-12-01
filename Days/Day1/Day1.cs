public class Day1 : IDay
{
    public int Day => 1;

    public void Run()
    {

        int part1Result = 0;
        int part2Result = 0;

        var input = File.ReadAllLines("Days/Day1/testInput.txt")
                            .Select(int.Parse)
                            .CountBy(n => n)
                            .ToDictionary();


        var mostCommon = input.OrderByDescending(n => n.Value).Take(3);
        part1Result = mostCommon.Select(x => x.Key).Aggregate((acc, n) => n * acc);

        var leastCommon = input.OrderBy(n => n.Value).Take(3);
        part2Result = leastCommon.Select(x => x.Key).Aggregate((acc, n) => n * acc);

        Console.WriteLine("=== Day 1 ===");

        // TODO: solve part 1
        Console.WriteLine($"Part 1: {part1Result}");

        // TODO: solve part 2
        Console.WriteLine($"Part 2: {part2Result}");
    }
}
