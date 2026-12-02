public class Day2 : IDay
{
	public int Day => 2;
	public string Pattern = "roygbv";
	public void Run()
	{
		var current = 'r';
		int part1Result = 0;
		int part2Result = 0;
		var program = File.ReadAllText("Days/Day2/testInput.txt");

		foreach (var color in program)
		{
			part1Result += DistanceToColor(current, color);

			current = color;
		}

		Console.WriteLine("=== Day 2 ===");

		// TODO: solve part 1
		Console.WriteLine($"Part 1: {part1Result}");

		// TODO: solve part 2
		Console.WriteLine($"Part 2: {part2Result}");
	}


	public int DistanceToColor(char current, char next)
	{
		var endingColor = 'v';
		int distance = 0;
		int i = Pattern.IndexOf(current);
		var maxDistance = 6;

		if (current == next)
		{
			return maxDistance;
		}

		while (distance <= 6)
		{

			if (Pattern[i] == next)
			{
				break;
			}

			distance++;

			if (Pattern[i] == endingColor)
			{
				i = 0;
				continue;
			}

			i++;
		}

		return distance;

	}

}
