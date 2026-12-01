using AoC2026;

namespace AoC2026_Test;
public class Day01_Test
    {
        [Theory]
            [InlineData("57\r\n57\r\n55\r\n57\r\n76\r\n78\r\n57\r\n45\r\n43\r\n78\r\n43\r\n76\r\n43\r\n78\r\n57\r\n45\r\n57\r\n76\r\n43\r\n43\r\n76", 186276)]
            public static void Day01Part1Test(string rawinput, int expectedValue)
            {
                Assert.Equal(expectedValue, Day01.Day01_Part1(Day01.Day01_ReadInput(rawinput)));
            }

            [Theory]
            [InlineData("57\r\n57\r\n55\r\n57\r\n76\r\n78\r\n57\r\n45\r\n43\r\n78\r\n43\r\n76\r\n43\r\n78\r\n57\r\n45\r\n57\r\n76\r\n43\r\n43\r\n76", 193050)]
            public static void Day01Part2Test(string rawinput, int expectedValue)
            {
                Assert.Equal(expectedValue, Day01.Day01_Part2(Day01.Day01_ReadInput(rawinput)));
            }
    }

