using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.XPath;

namespace AoC2026;

public static class Day03
{
    public class Day03_Input : HashSet<(int, int)>   //Define input type
    {    }
    public static void Day03_Main()
    {
        var input = Day03_ReadInput();
        Console.WriteLine($"Day03 Part1: {Day03_Part1(input)}");
        Console.WriteLine($"Day03 Part2: {Day03_Part2(input)}");
    }

    public static Day03_Input Day03_ReadInput(string rawinput = "")
    {
        if (rawinput == "")
        {
            rawinput = new StreamReader("Day03\\Day03_input.txt").ReadToEnd();
        }

        var result = new Day03_Input();
        
        var x = 0;
        foreach (string line in rawinput.Split('\n'))
        {
            var y = 0;  
            foreach (char c in line.Trim())
            {
                if (c == '#') 
                {
                    result.Add((x, y));
                }
                y++;
               
            }

            x++;
        }

        return result;
    }


    public static int Day03_Part1(Day03_Input input)
    {
        var sumOfSquares = 0;
        for (int i = 0; i < input.Count - 1; i++)
        { 
            for (int j = i + 1; j < input.Count; j++)
            {
                //Assume that the two points are opposite corners of a square
                var (x1, y1) = input.ElementAt(i);
                var (x2, y2) = input.ElementAt(j);
                if (x1 == x2 || y1 == y2)
                {
                    continue;
                }
                if (x1 - x2 == y1 - y2)
                {
                    var s = Math.Abs(x1 - x2);
                    var x = Math.Min(x1, x2);
                    var y = Math.Min(y1, y2);

                    if (input.Contains((x, y)) && input.Contains((x + s, y)) && input.Contains((x, y + s)) && input.Contains((x + s, y + s)))
                    {
                        sumOfSquares += 1;
                    }
                }
            }
        }
        return sumOfSquares;
    }
    public static int Day03_Part2(Day03_Input input)
    {
        var sumOfSquares = 0;
        for (int i = 0; i < input.Count - 1; i++)
        {
            for (int j = i + 1; j < input.Count; j++)
            {
                //Assume that the two points are one of the side of a square, but check direction to avoid double counting
                var (x1, y1) = input.ElementAt(i);
                var (x2, y2) = input.ElementAt(j);


                var sx = x2 - x1;
                var sy = y2 - y1;
                if (sx < 0 && sy < 0) continue; //check direction, only keep one quadrant


                // by definition this exists: input.Contains((x1, y1)) && input.Contains((x1+sx=y2, y1+sy=y2))
                if (input.Contains((x1-sy, y1+sx)) && input.Contains((x1 - sy + sx, y1 + sx + sy)))
                {
                    sumOfSquares += 1;
                }

            }
        }
        return sumOfSquares/2; //I need to check why it counts twice
    }


}

