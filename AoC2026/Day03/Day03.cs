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
        var result = Day03_Part12(input);
        Console.WriteLine($"Day03 Part1: {result.Item1}");
        Console.WriteLine($"Day03 Part2: {result.Item2}");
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

    public static (int, int) Day03_Part12(Day03_Input input)
    {
        var sumOfSquares1 = 0;
        var sumOfSquares2 = 0;
        using var firstEnum = input.GetEnumerator();
        while (firstEnum.MoveNext())
        {
            var secondEnum = firstEnum;
            while (secondEnum.MoveNext())
            {
                //Assume that the two points are one of the side of a square, but check direction to avoid double counting
                var (x1, y1) = firstEnum.Current;
                var (x2, y2) = secondEnum.Current;


                var sx = x2 - x1;
                var sy = y2 - y1;
                
               // if (sx < 0 || sy < 0) continue; //check direction, only keep one quadrant 
               //this is not enough check, keep the divide by two


                // by definition this exists: input.Contains((x1, y1)) && input.Contains((x1+sx=y2, y1+sy=y2))
                if (input.Contains((x1 - sy, y1 + sx)) && input.Contains((x1 - sy + sx, y1 + sx + sy)))
                {
                    sumOfSquares2 += 1;
                    if (x1 == x2 || y1 == y2)
                    {
                        sumOfSquares1 += 1;
                    }
                }
            }
        }

        return (sumOfSquares1/2, sumOfSquares2/2); //I need to check why it counts twice
    }

}

