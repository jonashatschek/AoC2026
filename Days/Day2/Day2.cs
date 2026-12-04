public class Day2 : IDay
{
	public int Day => 2;
	public string Pattern = "roygbv";

	public void Run()
	{
		var program = File.ReadAllText("Days/Day2/input.txt");

		int part1Result = GetTotalDistance(program);

		int part2Result = GetTotalDistance(ReorderProgram(program));

		Console.WriteLine("=== Day 2 ===");

		Console.WriteLine($"Part 1: {part1Result}");

		Console.WriteLine($"Part 2: {part2Result}");
	}

	public int GetTotalDistance(string program)
	{
		var current = Pattern[0];
		int result = 0;
		foreach (var color in program)
		{
			result += DistanceToColor(current, color);
			current = color;
		}

		return result;
	}

	public int DistanceToColor(char current, char next)
	{

		if (current == next)
		{
			return Pattern.Length;
		}

		return (Pattern.IndexOf(next) - Pattern.IndexOf(current) + 6) % Pattern.Length;
	}

	public string ReorderProgram(string program)
	{
		var occurences = new Dictionary<char, int>();

		foreach (var color in Pattern)
		{
			occurences.Add(color, program.Count(c => c == color));
		}

		var reorderedProgram = new string(string.Empty).PadRight(occurences['r'], 'r');

		foreach (var kvp in occurences.Where(c => c.Key != 'r').OrderByDescending(kvp => Pattern.IndexOf(kvp.Key)))
		{
			reorderedProgram = reorderedProgram.PadRight(reorderedProgram.Length + kvp.Value, kvp.Key);
		}

		return reorderedProgram;
	}
}