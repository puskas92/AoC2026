using AoC2026;

namespace AoC2026_Test;

public class Day05_Test
{
    [Theory]
    [InlineData("[9] [*9] [/2] [1->9] [oct] [bksp]", 4268)]
    public static void Day05Part1Test(string rawinput, int expectedValue)
    {
        Assert.Equal(expectedValue, Day05.Day05_Part12(Day05.Day05_ReadInput(rawinput), true));
    }

    [Theory]
    [InlineData("[3]", 3, 33)]
    [InlineData("[3]", 0, 3)]
    [InlineData("[*11]", 0, 0)]
    [InlineData("[*11]", 123, 1353)]
    [InlineData("[/7]", 118, 16)]
    [InlineData("[/7]", 16, 2)]
    [InlineData("[1->8]", 101, 808)]
    [InlineData("[0->8]", 0, 8)]
    [InlineData("[oct]", 123, 173)]
    [InlineData("[oct]", 173, 255)]
    [InlineData("[bksp]", 26, 2)]
    [InlineData("[bksp]", 2, 0)]
    [InlineData("[bksp]", 0, 0)]
    public static void Day05OperationTest(string operation, int currentValue, int expectedValue)
    {
        Assert.Equal(expectedValue, Day05.Day05_CalculateNewValue(currentValue, new Day05.Day05_Operation(operation)));
    }

    [Theory]
    [InlineData("[9] [*9] [/2] [1->9] [oct] [bksp]", 35332647)]
    public static void Day05Part2Test(string rawinput, int expectedValue)
    {
        Assert.Equal(expectedValue, Day05.Day05_Part12(Day05.Day05_ReadInput(rawinput), false));
    }
}

