// Assignment 3.1
//
//--------------------------------------------------------------------
//
// 4.Write a function which takes an array as input and finds the first
// occurrence of 2 consecutive 1s and changes their value to 0.
// 
// For e.g: Input: [0, 2, 1, 1, 9, 1, 1]
// 
// Output: [0, 2, 0, 0, 9, 1, 1]
//
//---------------------------------------------------------------------
using Spectre.Console;
using System;

#region StartupTasks
// Clearscreen and Welcome message using Spectre.Console
AnsiConsole.Clear();
AnsiConsole.Write(new Panel("[gray]Assignment 3.1: StringBuilder to return even numbers[/]").BorderColor(Color.MediumVioletRed));
#endregion


AnsiConsole.MarkupLine($"\n\n[red on white]Method 1:[/]");



IntegerArraySearchAndUpdate iObj = new();

while (true)
{ 
    iObj.ResetArray();
    iObj.PrintArray();
    if (iObj.ProcessChange())
        Console.Beep(); // beep if modified integer array
    iObj.PrintArray();

    Console.Write("\nPress Q to quit or ENTER to test the function again.");
    if (Console.ReadLine().Trim().Equals("q", StringComparison.OrdinalIgnoreCase) == true)
    {
        break;
    }
    Console.WriteLine("------------------------------------------------");
}




public class IntegerArraySearchAndUpdate
{
    //------------------------------------------------------------------
    int[]? RandomNumbers { get; set; }
    int? ChangedLocation { get; set; }
    //------------------------------------------------------------------
    const int MAXLENGTH = 30;
    //------------------------------------------------------------------
    public IntegerArraySearchAndUpdate()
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
    public bool ProcessChange()
    {
        ChangedLocation = -1;
        if (RandomNumbers.Length < 2)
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









#region ShutdownTasks
// // ------------------------------------------------------------------------
// // End of Code, wait for user to press enter, and clear background
// Console.ReadLine();  // redundant since in 3rd part user already asked if they want to quit etc
// AnsiConsole.Clear();
//
#endregion

