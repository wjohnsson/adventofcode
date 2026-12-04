using adventofcode.Lib;

namespace AdventOfCode.Y2026.D01;

public partial class DustyShed : ISolver
{
    public object PartOne(string input)
    {
        var lines = input.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        var nums = lines.Select(int.Parse);
        return nums.GroupBy(n => n)
                   .OrderByDescending(group => group.Count())
                   .Take(3)
                   .Select(group => group.Key)
                   .Product();
    }

    public object? PartTwo(string input)
    {
        var lines = input.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        var nums = lines.Select(int.Parse);
        return nums.GroupBy(n => n)
                   .OrderBy(group => group.Count())  // only difference from part 1
                   .Take(3)
                   .Select(group => group.Key)
                   .Product();
    }
}