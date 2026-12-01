using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.XPath;

namespace AoC2026;

public static class Day01
{
    public class Day01_Input : Dictionary<int, int> //Define input type
    {
    }
    public static void Day01_Main()
    {
        var input = Day01_ReadInput();
        Console.WriteLine($"Day01 Part1: {Day01_Part1(input)}");
        Console.WriteLine($"Day01 Part2: {Day01_Part2(input)}");
    }

    public static Day01_Input Day01_ReadInput(string rawinput = "")
    {
        if (rawinput == "")
        {
            rawinput = new StreamReader("Day01\\Day01_input.txt").ReadToEnd();
        }

        var result = new Day01_Input();

        foreach (string line in rawinput.Split(new string[] { "\r\n", "\r", "\n" }, StringSplitOptions.None).Select(s => s.Trim()))
        {
            var key = int.Parse(line);
            if (result.ContainsKey(key))
            {
                result[key]++;
            }
            else
            {
                result[key] = 1;
            }
        }

        return result;
    }


    public static int Day01_Part1(Day01_Input input)
    {

        return input.OrderByDescending(v => v.Value).Take(3).Aggregate(1, (a, b) => a * b.Key);
    }

    public static int Day01_Part2(Day01_Input input)
    {
        return input.OrderBy(v => v.Value).Take(3).Aggregate(1, (a, b) => a * b.Key);
    }


}


