#!/user/bin/env -S dotnet --
#:include ../AocBase.cs
#:project ../AocHelper/AocHelper.csproj

namespace Aoc.MyProject;

internal abstract class Solution : AocBase
{
    private static readonly ExecutionArgs ExecutionArgs = new()
    {
        Title = "\n## Day 0: Change the title ##",
        AdventOfCode = "https://adventofcode.com/2026/day/0",
        ExpectedPartOne = 0,
        ExpectedPartTwo = 0
    };

    private static int Main(string[] args)
    {
        if (args.Length == 0)
        {
            Console.Write("No input files specified in command line");
            return 1;
        }
        
        return Execute(args, ExecutionArgs, PartOne, PartTwo);    
    }

    private static Result PartOne(string input)
    {
        var lines = input.Split('\n', StringSplitOptions.RemoveEmptyEntries);
        
        return lines.Length;
    }

    private static Result PartTwo(string input)
    {
        var lines = input.Split('\n', StringSplitOptions.RemoveEmptyEntries);
        
        return lines.Length;
    }
}