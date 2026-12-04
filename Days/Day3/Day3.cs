public class Day3 : IDay
{
    public int Day => 3;

    public void Run()
    {
        var input = File.ReadAllText("Days/Day3/testInput.txt");

        //todo scan # to right. When another # is encountered, see if it has corresponding # in south SE and SW

        int part1Result = 0;
        int part2Result = 0;
        Console.WriteLine("=== Day 3 ===");

        // TODO: solve part 1
        Console.WriteLine($"Part 1: {part1Result}");

        // TODO: solve part 2
        Console.WriteLine($"Part 2: {part2Result}");
    }
}
