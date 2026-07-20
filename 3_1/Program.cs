// Assignment 3.1
//
//--------------------------------------------------------------------
//
// Return even numbers
// Write a method that returns a string of even numbers greater than 0 and less than 100.
//
// (Use StringBuilder class)
//
// Expected input and output
//
// ReturnEvenNumbers() → "2 4 6 8 10 12 14 16 18 20 22 24 26 28 30 32 34 36 38 40 42 44 46 48 50 52 54 56 58 60 62 64 66 68 70 72 74 76 78 80 82 84 86 88 90 92 94 96 98"
//
//---------------------------------------------------------------------
using System;
using System.Text;
using Spectre.Console;

#region StartupTasks
// Clearscreen and Welcome message using Spectre.Console
AnsiConsole.Clear();
AnsiConsole.Write(new Panel("[gray]Assignment 3.1: StringBuilder to return even numbers[/]").BorderColor(Color.MediumVioletRed));
#endregion










// Pseudocode restatement of problem:
//
// from 0 to 100, skipping all odds (so up by 2 per iteration), print to a string
//    use string builder... found an Append(i).Append(' '); function... 
//    ReturnEvenNumbers()
//
AnsiConsole.MarkupLine("\n\n[red on white]Method 1 - ReturnEvenNumbers_UsingForLoop[/]");
Console.WriteLine(ReturnEvenNumbers_UsingForLoop());
Console.WriteLine();


AnsiConsole.MarkupLine("\n\n[red on white]Method 2 - ReturnEvenNumbers_UsingModulus[/]");
Console.WriteLine(ReturnEvenNumbers_UsingModulus());
Console.WriteLine();





static string ReturnEvenNumbers_UsingForLoop(int lowBoundsInclusive = 2, int highBoundsInclusive = 98)
{
    StringBuilder sb = new();
    char separatorCharacter = ' ';
    for (int i = lowBoundsInclusive; i <= highBoundsInclusive; i += 2)
    {
        sb.Append(i).Append(separatorCharacter);
    }
    return sb.ToString();
}

static string ReturnEvenNumbers_UsingModulus(int lowBoundsInclusive = 2, int highBoundsInclusive = 98)
{
    StringBuilder sb = new();
    char separatorCharacter = ' ';
    for (int i = lowBoundsInclusive; i <= highBoundsInclusive; i++)
    {
        if (i % 2 == 0)
        {
            sb.Append(i).Append(separatorCharacter);
        }
    }
    return sb.ToString();
}










#region ShutdownTasks
// // ------------------------------------------------------------------------
// // End of Code, wait for user to press enter, and clear background
// Console.ReadLine();  // redundant since in 3rd part user already asked if they want to quit etc
// AnsiConsole.Clear();
//
#endregion

