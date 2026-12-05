using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Security;
using System.Text;
using System.Threading.Tasks;
using System.Xml.XPath;

namespace AoC2026;

public static class Day05
{
    public class Day05_Input : List<Day05_Operation> //Define input type
    {

    }

    public record Day05_Operation(Day05_OperationType operationType, int value1 = 0, int value2 = 0)
    {
        public Day05_Operation(string rawstring ) :this(Day05_OperationType.Append, 0, 0)   
        {
            var rawCommand2 = rawstring.Trim().TrimStart('[').TrimEnd(']');
            switch (rawCommand2[0])
            {
                case '*':
                    this.operationType = Day05_OperationType.Multiply;
                    this.value1 = int.Parse(rawCommand2.Substring(1));
                    break;
                case '/':
                    this.operationType = Day05_OperationType.Divide;
                    this.value1 = int.Parse(rawCommand2.Substring(1));
                    break;
                case 'o':
                   this.operationType = Day05_OperationType.Oct;
                    break;
                case 'b':
                    this.operationType = Day05_OperationType.Bksp;
                    break;

                default: //append or replace
                    if (rawCommand2.Contains("->"))
                    {   
                        var rawints = rawCommand2.Split("->").Select(int.Parse).ToArray();
                        this.operationType = Day05_OperationType.Replace;
                        this.value1 = rawints[0];
                        this.value2 = rawints[1];
                    }
                    else
                    {
                        this.operationType = Day05_OperationType.Append;
                        this.value1 = int.Parse(rawCommand2);
                    }
                    break;
            }
        }
    }

    public enum Day05_OperationType
    {
        Append,
        Multiply,
        Divide,
        Replace,
        Oct,
        Bksp,
    }

    public static void Day05_Main()
    {
        var input = Day05_ReadInput();
        Console.WriteLine($"Day05 Part1: {Day05_Part12(input,true)}");
        Console.WriteLine($"Day05 Part2: {Day05_Part12(input,false)}");
    }

    public static Day05_Input Day05_ReadInput(string rawinput = "")
    {
        if (rawinput == "")
        {
            rawinput = new StreamReader("Day05\\Day05_input.txt").ReadToEnd();
        }

        var result = new Day05_Input();

        foreach (string rawCommand in rawinput.Split(' '))
        {
            result.Add(new Day05_Operation(rawCommand));
        }

        return result;
    }
    public static long Day05_Part12(Day05_Input input, bool isPart1)
    {
        var CheckQueue = new PriorityQueue<int, int>();
        var Numbers = new HashSet<int>();
        CheckQueue.Enqueue(0, 0);

        var btpress = 0;
        var currentValue = 0;  
        while(CheckQueue.TryDequeue(out currentValue, out btpress))
        {
            foreach (var operation in input)
            {

                if (currentValue == 0 && !(operation.operationType == Day05_OperationType.Append || operation.operationType == Day05_OperationType.Replace)) continue; //if current value is 0, only append or replace operations are valid

                int newValue = Day05_CalculateNewValue(currentValue, operation);
                if ((!isPart1) && newValue > 9999) continue; //skip values greater than four digits
                if (!Numbers.Contains(newValue))
                {
                    Numbers.Add(newValue);
                    if(isPart1 && (btpress + 1 >= 3)) continue; //for part 1, only allow 3 button presses
                    CheckQueue.Enqueue(newValue, btpress + 1);
                }
            }
        }

        return Numbers.Sum(v => (long)v);
    }

    public static int Day05_CalculateNewValue(int currentValue, Day05_Operation operation)
    {
        var newValue = currentValue;
        switch (operation.operationType)
        {
            case Day05_OperationType.Append:
                newValue = currentValue * 10 + operation.value1;
                break;
            case Day05_OperationType.Multiply:
                newValue = currentValue * operation.value1;
                break;
            case Day05_OperationType.Divide:
                Debug.Assert(operation.value1 != 0, "Division by zero is not allowed.");
                newValue = currentValue / operation.value1;
                break;
            case Day05_OperationType.Replace:
                newValue = int.Parse(currentValue.ToString().Replace(operation.value1.ToString(), operation.value2.ToString()));
                break;
            case Day05_OperationType.Oct:
                newValue = Convert.ToInt32(Convert.ToString(currentValue, 8));
                break;
            case Day05_OperationType.Bksp:
                newValue = currentValue / 10;
                break;
        }

        return newValue;
    }
}

