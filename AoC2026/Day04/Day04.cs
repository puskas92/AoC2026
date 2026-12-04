using Microsoft.Extensions.Logging;
using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Xml.XPath;

namespace AoC2026;

public static class Day04
{
    public class Day04_Input : List<string> //Define input type
    { 
    }
    public static void Day04_Main()
    {
        var input = Day04_ReadInput();
        Console.WriteLine($"Day04 Part1: {Day04_Part1(input)}");
        Console.WriteLine($"Day04 Part2: {Day04_Part2(input)}");
    }

    public static Day04_Input Day04_ReadInput(string rawinput = "")
    {
        if (rawinput == "")
        {
            rawinput = new StreamReader("Day04\\Day04_input.txt").ReadToEnd();
        }

        var result = new Day04_Input();

        foreach (string line in rawinput.Split('\n'))
        {
            result.Add(line.Trim());
        }

        return result;
    }


    public static int Day04_Part1(Day04_Input  input)
    {
        return input.Sum(line => Day04_Part12_Logic(line));
    }
    public static int Day04_Part2(Day04_Input input)
    {
        return Day04_Part12_Logic(string.Join("", input));
    }

    private static int Day04_Part12_Logic(string line)
    {
        var validChars = line.Distinct().Where(c => c != '?').ToArray();
        if (validChars.Length <= 1) return 1;
        var minLength = validChars.Count();

    sectionLengthFor: for (int sl = minLength; sl <= line.Length; sl++) //sl: section length
        {
            for (int sp = 0; sp < sl; sp++) //sp: section position
            {
                char poschar = '?';
                for (int p = sp; p < line.Length; p += sl) //p: position in line for the section position
                {
                    if (line[p] != '?')
                    {
                        if (poschar == '?') poschar = line[p];
                        else if (poschar != line[p]) continue sectionLengthFor;
                    }
                }
            }
            return sl;
        }

        return -1;
    }

}

