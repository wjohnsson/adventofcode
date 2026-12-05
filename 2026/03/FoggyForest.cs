using System.Diagnostics;
using adventofcode.Lib;

namespace AdventOfCode.Y2026.D03;

public class FoggyForest : ISolver
{
    public object PartOne(string input)
    {
        var grid = input.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).ToList();
        int H = grid.Count;
        int W = grid[0].Length;
        Debug.Assert(W == H);  // input grid is assumed to be square
        int gridSize = W;

        int squaresFound = 0;
        for (int sideLength = 1; sideLength <= H; sideLength++)
        {
            for (int r = 0; r < (gridSize - sideLength); r++)
            {
                for (int c = 0; c < (gridSize - sideLength); c++)
                {
                    if (grid[r][c] == '#'  // top left
                        && grid[r][c + sideLength] == '#'  // top right
                        && grid[r + sideLength][c] == '#'  // bottom left
                        && grid[r + sideLength][c + sideLength] == '#')  // bottom right
                    {
                        squaresFound++;
                    }
                }
            }
        }

        return squaresFound;
    }

    public object? PartTwo(string input)
    {
        var grid = input.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).ToList();
        int gridSize = grid.Count;

        // Brute force: slide kernels of rotated squares across the grid
        var kernels = GetKernels(gridSize);
        int squaresFound = 0;
        foreach (var ((r1, c1), (r2, c2), (r3, c3)) in kernels)
        {
            for (int r = 0; r < gridSize; r++)
            {
                for (int c = 0; c < gridSize; c++)
                {
                    try
                    {
                        if (grid[r][c] == '#'
                        && grid[r + r1][c + c1] == '#'
                        && grid[r + r2][c + c2] == '#'
                        && grid[r + r3][c + c3] == '#')
                        {
                            squaresFound++;
                        }
                    }
                    catch (Exception)
                    {
                        // inefficient but can't be bothered with oob checks
                    }
                }
            }
        }
        return squaresFound;
    }

    /// <returns>Offsets for each corner in (row, col) format</returns>
    private static List<((int, int), (int, int), (int, int))> GetKernels(int gridSize)
    {
        var kernels = new List<((int,int), (int,int), (int,int))>();
        // Rotate each possible square
        for (int l = 0; l < gridSize; l++)
        {
            kernels.AddRange(GetOffsets(l));
        }

        return kernels;
    }

    private static IEnumerable<((int, int), (int, int), (int, int))> GetOffsets(int l)
    {
        for (int r = 0; r < l; r++)
        {
            // Clockwise order
            yield return (
                (r, l - r),
                (l, l - 2*r),
                (l - r, -r)
            );
        }
    }
}


/*
*
L=1
....
.##.
.##.
....
((0,1),(1,1),(1,0))

---------------

L=2,r=0
.....
.#.#.
.....
.#.#.
.....
((0,2),(2,2),(2,0))

L=2,r=1
.#.
#.#
.#.
((1,1),(2,0),(1,-1))

--------------

L=4,r=0
#...#
.....
.....
.....
#...#
((0,4),(4,4),(4,0))

L=4,r=1
.#...
....#
.....
#....
...#.
((1,3),(4,2),(3,-1))

..#..
.....
#...#
.....
..#..
((2,2),(4,0),(2,-2))

...#.
#....
.....
....#
.#...
((3,1),(4,-2),(1,-3))

*/
