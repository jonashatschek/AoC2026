public class Day2 : IDay
{
	public int Day => 2;
	public string Pattern = "roygbv";

	// public Dictionary<char, int> DistancesFromStartDictionary = new()
	// {
	// 	{ 'r', 0}, { 'o', 1}, { 'y',2}, { 'g', 3}, { 'b', 4}, { 'v', 5}
	// };
	public void Run()
	{
		var current = Pattern[0];
		int part1Result = 0;
		int part2Result = 0;
		var program = File.ReadAllText("Days/Day2/testInput.txt");

		foreach (var color in program)
		{
			part1Result += DistanceToColor(current, color);
			current = color;
		}

		Console.WriteLine("=== Day 2 ===");

		Console.WriteLine($"Part 1: {part1Result}");

		Console.WriteLine($"Part 2: {part2Result}");
	}

	public int DistanceToColor(char current, char next)
	{
		int distance = 0;
		int i = Pattern.IndexOf(current);

		if (current == next)
		{
			return Pattern.Length;
		}

		while (distance <= 6)
		{

			if (Pattern[i] == next)
			{
				break;
			}

			distance++;

			if (Pattern[i] == Pattern[^1])
			{
				i = 0;
				continue;
			}

			i++;
		}

		return distance;
	}

}
