using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.XPath;

namespace AoC2026;

public static class Day02
{
    public static List<char> WayPointList = new List<char> { 'r', 'o', 'y', 'g', 'b', 'v' };
    public class Day02_Input : List<char> //Define input type
    {
        
    }
    public static void Day02_Main()
    {
        var input = Day02_ReadInput();
        Console.WriteLine($"Day02 Part1: {Day02_Part1(input)}");
        Console.WriteLine($"Day02 Part2: {Day02_Part2(input)}");
    }

    public static Day02_Input Day02_ReadInput(string rawinput = "")
    {
        if (rawinput == "")
        {
            rawinput = new StreamReader("Day02\\Day02_input.txt").ReadToEnd();
        }

        var result = new Day02_Input();

        foreach (char c in rawinput)
        {
            result.Add(c);
        }

        return result;
    }


    public static int Day02_Part1(Day02_Input input)
    {
        char currentPos = 'r';
        int distance = 0;
        foreach (char nextPos in input)
        {
            distance += Day02_Part1_CalculateNextDistance(input, currentPos, nextPos);
            currentPos = nextPos;
        }
        return distance;
    }

    public static int Day02_Part1_CalculateNextDistance(Day02_Input input, char currentPos, char nextPos)
    {
        int currentIndex = WayPointList.IndexOf(currentPos);
        int nextIndex = WayPointList.IndexOf(nextPos);

        if (nextIndex > currentIndex)
        {
            return nextIndex - currentIndex;
        }
        else
        {
            return WayPointList.Count - currentIndex + nextIndex;
        }
    }

    public static int Day02_Part2(Day02_Input input)
    {
        var newOrder = new List<char> { 'r', 'v', 'b', 'g', 'y', 'o' };
        input.Sort(delegate(char x, char y)
        {
           return newOrder.IndexOf(x).CompareTo(newOrder.IndexOf(y));
        });

        return Day02_Part1(input);
    }


}

