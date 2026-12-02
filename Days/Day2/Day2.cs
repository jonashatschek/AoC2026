public class Day2 : IDay
{
	public int Day => 2;
	public string Pattern = "roygbv";
	public void Run()
	{
		// var pattern = "roygbv";
		var current = 'r';
		int part1Result = 0;

		var program = File.ReadAllText("Days/Day2/testInput.txt");

		foreach (var color in program)
		{
			part1Result += DistanceToColor(current, color);
			current = color;
		}


		int part2Result = 0;
		Console.WriteLine("=== Day 2 ===");

		// TODO: solve part 1
		Console.WriteLine($"Part 1: {part1Result}");

		// TODO: solve part 2
		Console.WriteLine($"Part 2: {part2Result}");
	}

	public int DistanceToColor(char current, char next)
	{
		var startingChar = 'r';
		var currentIndex = Pattern.IndexOf(current);
		int distance = 0;

		for (int i = currentIndex; i <= 6; i++)
		{
			if (Pattern.IndexOf(Pattern[i]) + 1 == Pattern.Length + 1)
			{
				i = 0;
			}

			var chari = Pattern[i];
			if (Pattern[i] == next)
			{
				break;
			}

			distance++;
		}

		return distance;

	}


}
