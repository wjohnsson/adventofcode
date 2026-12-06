using System.Diagnostics;
using adventofcode.Lib;

namespace AdventOfCode.Y2026.D04;

public class PerilousPier : ISolver
{
    public object PartOne(string input)
    {
        var lines = input.Split("\n", StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        return lines.Sum(BestInstructionLength);
    }

    public object? PartTwo(string input)
    {
        return BestInstructionLength(input.ReplaceLineEndings(""));
    }

    private static int BestInstructionLength(string line)
    {
        bool solutionFound = false;
        var indexesByColor = GetIndexesByColor(line);
        // The instruction length must at least be the number of colors
        int L = Math.Max(indexesByColor.Keys.Count, 1);
        while (L <= line.Length)
        {
            if (IsValidInstructionLength(L, indexesByColor))
            {
                solutionFound = true;
                break;
            }
            L++;
        }
        // Sanity-check: each line must have a solution
        Debug.Assert(solutionFound, $"Expected {line} to have a solution");
        return L;
    }

    private static bool IsValidInstructionLength(int L, Dictionary<char, List<int>> indexesByColor)
    {
        if (indexesByColor.Count == 0) return true;  // only '?'

        const char unclaimed = default;
        var colorAt = new char[L];

        foreach (var (color, indexes) in indexesByColor)
        {
            foreach (int index in indexes)
            {
                int i = index % L;
                bool isClaimed = colorAt[i] != unclaimed;
                if (isClaimed && colorAt[i] != color)
                {
                    return false;  // can't have two colors on the same spot
                }
                colorAt[i] = color;
            }
        }
        return true;  // all colors have different spots 
    }

    private static Dictionary<char, List<int>> GetIndexesByColor(string line)
    {
        Dictionary<char, List<int>> indexesByColor = [];
        for (int i = 0; i < line.Length; i++)
        {
            char c = line[i];
            if (c != '?')
            {
                if (!indexesByColor.TryGetValue(c, out var list))
                {
                    indexesByColor[c] = list = [];
                }
                list.Add(i);
            }
        }
        return indexesByColor;
    }
}