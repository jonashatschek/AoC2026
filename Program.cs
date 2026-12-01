using System.Reflection;
using System.Diagnostics;

class Program
{
    static void Main(string[] args)
    {

        var days = Assembly.GetExecutingAssembly()
            .GetTypes()
            .Where(t => typeof(IDay).IsAssignableFrom(t) && !t.IsInterface && !t.IsAbstract)
            .Select(t => (IDay)Activator.CreateInstance(t)!)
            .ToDictionary(d => d.Day);

        if (days.Count == 0)
        {
            Console.WriteLine("No days found. Creating Day 1...");

            var psi = new ProcessStartInfo
            {
                FileName = "pwsh",
                ArgumentList = { "-ExecutionPolicy", "Bypass", "-File", "new-day.ps1", "1" },
                UseShellExecute = false
            };

            var process = Process.Start(psi);
            process?.WaitForExit();

            Console.WriteLine("Rebuild and run again to start solving!");
            return;
        }

        Console.Write("Which day? \nPress any non numeric key to run all days. ");
        var input = Console.ReadLine();

        if (!int.TryParse(input, out var dayNumber))
        {
            Console.WriteLine("Running all days...\n");

            foreach (var d in days.Values.OrderBy(d => d.Day))
            {
                Console.WriteLine($"Running Day {d.Day}...\n");
                d.Run();
                Console.WriteLine();
            }
            return;
        }

        if (days.TryGetValue(dayNumber, out var day))
        {
            Console.WriteLine($"Running Day {dayNumber}...\n");
            day.Run();
        }
        else
        {
            Console.WriteLine($"Day {dayNumber} not found.");
        }
    }
}
