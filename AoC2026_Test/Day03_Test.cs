using AoC2026;

namespace AoC2026_Test;

public class Day03_Test
{
    [Theory]
    [InlineData("#...#\r\n.....\r\n.....\r\n.....\r\n#...#", 1)]
    [InlineData(".#..#\r\n.....\r\n.....\r\n.#..#\r\n.....", 1)]
    [InlineData(".....\r\n.....\r\n.##..\r\n.##..\r\n.....", 1)]
    [InlineData("#.###\r\n.##.#\r\n##.##\r\n.#.#.\r\n.##.#", 1)]
    [InlineData("#..#\r\n.##.\r\n.##.\r\n#..#", 2)]
    [InlineData("#...#\r\n.....\r\n..#.#\r\n.....\r\n#.#.#", 2)]
    [InlineData("#...#..\r\n.......\r\n..#...#\r\n.......\r\n#...#..\r\n.......\r\n..#...#", 2)]
    [InlineData(".##..\r\n.##.#\r\n.....\r\n#.##.\r\n..##.", 2)]
    [InlineData("#.#.#\r\n.....\r\n#.#.#\r\n.....\r\n#.#.#", 5)]
    [InlineData("#####\r\n#####\r\n#####\r\n#####\r\n#####", 30)]
    public static void Day03Part1Test(string rawinput, int expectedValue)
    {
        Assert.Equal(expectedValue, Day03.Day03_Part12(Day03.Day03_ReadInput(rawinput)).Item1);
    }

    [Theory]
    [InlineData("#...#\r\n.....\r\n.....\r\n.....\r\n#...#", 1  )]
    [InlineData(".#...\r\n....#\r\n.....\r\n#....\r\n...#.", 1)]
    [InlineData("..#..\r\n.....\r\n#...#\r\n.....\r\n..#..", 1)]
    [InlineData("....#..\r\n.......\r\n#......\r\n.......\r\n......#\r\n.......\r\n..#....", 1)]
    [InlineData("#..#..#\r\n.......\r\n.......\r\n#..#..#\r\n.......\r\n.......\r\n#..#..#", 6)]
    [InlineData("..#....\r\n....#..\r\n.#....#\r\n...#...\r\n#....#.\r\n..#....\r\n....#..", 6)]
    [InlineData("#.###\r\n.##.#\r\n##.##\r\n.#.#.\r\n.##.#", 5)]
    [InlineData("#######\r\n#######\r\n#######\r\n#######\r\n#######\r\n#######\r\n#######", 196)]
    public static void Day03Part2Test(string rawinput, int expectedValue)
    {
        Assert.Equal(expectedValue, Day03.Day03_Part12(Day03.Day03_ReadInput(rawinput)).Item2);
    }
}

