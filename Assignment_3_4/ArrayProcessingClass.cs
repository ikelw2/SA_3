using Spectre.Console;
using System;


namespace ArrayProcessingClassNamepace;

internal class ArrayProcessingClass
{
    //------------------------------------------------------------------
    int[]? RandomNumbers { get; set; }
    int? ChangedLocation { get; set; }
    //------------------------------------------------------------------
    const int MAXLENGTH = 30;
    //------------------------------------------------------------------
    public ArrayProcessingClass()
    {
        RandomNumbers = new int[MAXLENGTH];
        ChangedLocation = -1;
    }
    //------------------------------------------------------------------
    public void ResetArray()
    {
        // reset value of bookmark
        ChangedLocation = -1;
        // reload array with random values
        Random random = new Random();
        for (int i = 0; i < RandomNumbers.Length; i++)
        {
            RandomNumbers[i] = random.Next(1, 6); // 1 is inclusive, 6 is exclusive, so could be 1, 2, 3, 4, 5
        }
    }
    //------------------------------------------------------------------
    public void PrintArray()
    {
        Console.Write("["); // print opening brackets

        if (ChangedLocation == -1) // if no changes
        {
            Console.Write(string.Join(", ", RandomNumbers)); // print all elements in white
        }

        else // if processing occurred (found and replaced 1,1 with 0,0)
        {
            for (int i = 0; i < RandomNumbers.Length; i++)
            {
                if (i == ChangedLocation || i == ChangedLocation + 1) // if element was changed
                {
                    AnsiConsole.Markup($"[green]{RandomNumbers[i].ToString()}[/]"); // print in green
                }
                else // if element remained unchanged
                {
                    Console.Write($"{RandomNumbers[i].ToString()}"); // print in white
                }
                if (i < RandomNumbers.Length - 1) // if not at end
                {
                    AnsiConsole.Markup(", "); // print comma 
                }
            }
        }
        Console.WriteLine("]"); // print closing brackets
    }
    //------------------------------------------------------------------
    public bool ProcessChange() // returns true if pattern found and changes made, false otherwise
    {
        // reset value of bookmark
        ChangedLocation = -1;

        if (RandomNumbers.Length < 2) // error check if array is too small to process effectively
        {
            Console.WriteLine("Error: unable to process - RandomNumbers is less than 2 elements long.");
            return false;
        }

        int i = 0;
        while (i + 1 < RandomNumbers.Length)
        {
            if (1 == RandomNumbers[i] && 1 == RandomNumbers[i + 1]) // found sequence 1,1
            {
                // save location
                ChangedLocation = i;
                // change 1,1 to 0,0
                RandomNumbers[i] = 0;
                RandomNumbers[i + 1] = 0;
                return true;
            }
            i++;
        }
        return false;
    }
    //------------------------------------------------------------------
}
