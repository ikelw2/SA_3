// Assignment 3.2
//
//--------------------------------------------------------------------
//
//  2.If year is leap
//  
//  Given a year as integer, write a method that checks if year is leap.
//  
//  Expected input and output
//  
//  IfYearIsLeap(2016) → true IfYearIsLeap(2018) → false
//
//---------------------------------------------------------------------
using System;
using System.Text;
using Spectre.Console;

#region StartupTasks
// Clearscreen and Welcome message using Spectre.Console
AnsiConsole.Clear();
AnsiConsole.Write(new Panel("[gray]Assignment 3.2: Determine Leap Year[/]").BorderColor(Color.MediumVioletRed));
#endregion







// based logic off of the following answer from google:
// 
// The pattern of leap years follows a strict three-step rule
// based on the Gregorian calendar to keep our tracking of time
// aligned with the Earth's orbit around the Sun.A year is a
// leap year if it fulfills the following conditions:
// 
// - Divisible by 4: The year must be evenly divisible by 4.
// - Not divisible by 100: If the year is also divisible by 100, it is not a leap year, unless...
// - Divisible by 400: If the year is divisible by 100 and also divisible by 400, it remains a leap year.


//AnsiConsole.MarkupLine("\n\n[red on white]Method 1 - call IsLeapYear for specific years [/]");
//AnsiConsole.MarkupLine($"IsLeapYear({2024}) --> [green]{IsLeapYear(2024)}[/]");
//AnsiConsole.MarkupLine($"IsLeapYear({2028}) --> [green]{IsLeapYear(2028)}[/]");
//AnsiConsole.MarkupLine($"IsLeapYear({2100}) --> [green]{IsLeapYear(2100)}[/]");
//AnsiConsole.MarkupLine($"IsLeapYear({2200}) --> [green]{IsLeapYear(2200)}[/]");
//AnsiConsole.MarkupLine($"IsLeapYear({2400}) --> [green]{IsLeapYear(2400)}[/]");


AnsiConsole.MarkupLine("\n\n[red on white]Method 2 - IfYearIsLeap loop[/]");
for (int i = 1500; i < 2500; i++) // tested up to 7k
{
    bool myAnswer = IsLeapYear(i);
    
    //bool myAnswer = (i % 4 == 0 && i % 100 != 0) || (i % 400 == 0); // google, works
    //bool myAnswer = i % 100 == 0 ? i % 400 == 0 : i % 4 == 0; // google, works, uses ternary function

    bool answer = DateTime.IsLeapYear(i); // built-in functionality is "best" for production
    bool correct = (myAnswer == answer);
    if (correct)
    {
        AnsiConsole.MarkupLine($"IfYearIsLeap({i}) --> [green]{answer}[/]");
    }
    else
    {
        AnsiConsole.MarkupLine($"IfYearIsLeap({i}) --> [red]{answer}[/]");
        Console.Beep();
        Console.WriteLine();  // looks good - no erroneous results after testing
    }
}
Console.WriteLine();
//Console.ReadLine();

// special cases are terminated first... 
// if they don't explicitly state you CAN use built-in functions, you usually cannot...



static bool IsLeapYear(int inputYear)
{
    if (inputYear % 4 == 0) // it is a leap year if divisible by 4, and...
    {
        if (inputYear % 100 == 0)
        {
            if (inputYear % 400 == 0) // if divisible by 100 and 400
            {
                return true;
            }
            else // if divisible by 100 but not also 400
            {
                return false;
            }
        }
        return true; // if just divisible by 4, then IS leap year
    }
    return false;
}










#region ShutdownTasks
// // ------------------------------------------------------------------------
// // End of Code, wait for user to press enter, and clear background
// Console.ReadLine();  // redundant since in 3rd part user already asked if they want to quit etc
// AnsiConsole.Clear();
//
#endregion


