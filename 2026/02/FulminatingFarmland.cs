using adventofcode.Lib;

namespace AdventOfCode.Y2026.D02;

public partial class FulminatingFarmland : ISolver
{
    const string Colors = "roygbv";

    public object PartOne(string input)
    {
        Dictionary<(char, char), int> distanceByColorToColor = GetDistances();
        var pos = 'r';
        int totalDistance = 0;
        foreach (var target in input)
        {
            totalDistance += distanceByColorToColor[(pos, target)];
            pos = target;
        }
        return totalDistance;
    }

    public object? PartTwo(string input)
    {
        Dictionary<(char, char), int> distanceByColorToColor = GetDistances();
        // Given a color, the best "to" colors ordered
        // r:
        //    (r, 6)
        //    (v, 5)
        //    (b, 4)
        //    ...
        var orderedDistancesByFromColor =
            distanceByColorToColor.GroupBy(item => item.Key.Item1)
                                  .ToDictionary(group => group.Key, group => group.OrderByDescending(item => item.Value).Select(item => (item.Key.Item2, item.Value)).ToList());

        // How many times we can "spend" each color
        var countByColor = input.CountBy(c => c)
                                .ToDictionary(item => item.Key, item => item.Value);
        var pos = 'r';
        int totalDistance = 0;
        foreach (var _ in input)
        {
            foreach (var (c, dx) in orderedDistancesByFromColor[pos])
            {
                if (countByColor.TryGetValue(c, out var count) && count > 0)
                {
                    totalDistance += dx;
                    countByColor[c]--;
                    pos = c;
                    break;
                }
            }
        }
        return totalDistance;
    }

    private static Dictionary<(char, char), int> GetDistances()
    {
        // Get distances from all colors to all other colors
        // (r, o): 1
        // (r, y): 2
        // (r, g): 3
        // (r, b): 4
        // ...
        var dxs = new Dictionary<(char, char), int>();
        var colorsRepeated = Colors + Colors;
        for (int i = 0; i < Colors.Length; i++)
        {
            for (int steps = 1; steps <= Colors.Length; steps++)
            {
                dxs.Add((Colors[i], colorsRepeated[i + steps]), steps);
            }
        }
        return dxs;
    }
}