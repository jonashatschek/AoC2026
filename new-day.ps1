param(
    [Parameter(Mandatory = $true)]
    [int]$Day
)

$day = $Day.ToString("0")
$dir = "Days/Day$day"

if (!(Test-Path $dir)) {
    New-Item -ItemType Directory -Path $dir | Out-Null
}

# Create test input file
$testInputFile = "$dir/testInput.txt"
if (!(Test-Path $testInputFile)) {
    New-Item -ItemType File -Path $testInputFile | Out-Null
}

# Create input file
$inputFile = "$dir/input.txt"
if (!(Test-Path $inputFile)) {
    New-Item -ItemType File -Path $inputFile | Out-Null
}

# Create DayXX.cs
$csFile = "$dir/Day$day.cs"
if (!(Test-Path $csFile)) {
    @"
public class Day$day : IDay
{
    public int Day => $Day;

    public void Run()
    {
        var input = File.ReadAllText("Days/Day$day/input.txt");
        int part1Result = 0;
        int part2Result = 0;
        Console.WriteLine("=== Day $day ===");

        // TODO: solve part 1
        Console.WriteLine($"Part 1: {part1Result}");

        // TODO: solve part 2
        Console.WriteLine($"Part 2: {part2Result}");
    }
}
"@ | Out-File $csFile -Encoding utf8
}

Write-Host "Created Day $day. Happy coding!"


#to use: run ./new-day.ps1 [day number], e.g. 3