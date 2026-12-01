public class Day1 : IDay
{
    public int Day => 1;

    public void Run()
    {

        var counts = File.ReadAllLines("Days/Day1/testInput.txt")
                            .Select(int.Parse)
                            .CountBy(n => n);

        int ProductOfKeys(IEnumerable<KeyValuePair<int, int>> items) =>
          items.Take(3).Select(i => i.Key).Aggregate((acc, kv) => acc * kv);

        var part1Result = ProductOfKeys(counts.OrderByDescending(n => n.Value));
        var part2Result = ProductOfKeys(counts.OrderBy(n => n.Value));

        Console.WriteLine("=== Day 1 ===");

        Console.WriteLine($"Part 1: {part1Result}");

        Console.WriteLine($"Part 2: {part2Result}");
    }
}
