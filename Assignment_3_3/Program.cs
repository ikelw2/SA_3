// Assignment 3.3
//
//--------------------------------------------------------------------
//
//  3.Write a program in C# Sharp to create a function to input a string and count number of spaces are in the string.
//
//  Test Data :
//  Please input a string : This is a test string.
//  Expected Output :
//  "This is a test string." contains 4 spaces
//
//---------------------------------------------------------------------
using Spectre.Console;
using System;
using System.Text;

#region StartupTasks
// Clearscreen and Welcome message using Spectre.Console
AnsiConsole.Clear();
AnsiConsole.Write(new Panel("[gray]Assignment 3.3: Count number of spaces in string[/]").BorderColor(Color.MediumVioletRed));
#endregion









string inputString = AnsiConsole.Prompt(
    new TextPrompt<string>("Please input a string: ")
    );

int numberOfSpaces = -99; // default value is negative to allow for test case of 0

AnsiConsole.MarkupLine("\n[red on white]Method 1 - getQtyOfDelimiters_Using_IndexOf [/]");
numberOfSpaces = getQtyOfDelimiters_Using_IndexOf(inputString);
AnsiConsole.MarkupLine($"\"{inputString}\" contains [green]{numberOfSpaces}[/] spaces.");

//AnsiConsole.MarkupLine("\n[red on white]Method 2 - getQtyOfDelimiters_Using_ReadOnlySpan_IndexOf [/]");
//AnsiConsole.MarkupLine($"\"{inputString}\" contains [green]{numberOfSpaces}[/] spaces.");

//AnsiConsole.MarkupLine("\n[red on white]Method 3 - getQtyOfDelimiters_Using_StringSplit [/]");
//AnsiConsole.MarkupLine($"\"{inputString}\" contains [green]{numberOfSpaces}[/] spaces.");

//AnsiConsole.MarkupLine("\n[red on white]Method 4 - [/]");
//AnsiConsole.MarkupLine($"\"{inputString}\" contains [green]{numberOfSpaces}[/] spaces.");

//AnsiConsole.MarkupLine("\n[red on white]Method 5 - [/]");
//AnsiConsole.MarkupLine($"\"{inputString}\" contains [green]{numberOfSpaces}[/] spaces.");



int getQtyOfDelimiters_Using_IndexOf(string inputString)
{
    string testString = String.Concat(inputString); // hopefully doesn't overwrite it...
    //string testString = inputString; // will this overwrite inputString?
    char delimiter = ' ';

    int count = 0;
    while (testString.Contains(delimiter))
    {
        //Console.WriteLine($"searching '{testString}' for ' ', count is {count}, testString.Length is {testString.Length}");
        count++;
        int index = testString.IndexOf(delimiter);
        testString = testString.Substring((index + 1)); // just use start index to get remainder
        //Console.WriteLine($"new testString is '{testString}'");
    }
    //Console.ReadLine();
    return count;
}


//int getQtyOfDelimiters_Using_ReadOnlySpan_IndexOf(string inputString)
//{
//    // Use of ReadOnlySpan<char> allows scanning of string without allocating any new heap memory for the substring
//    ReadOnlySpan<char> testString = inputString; // hopefully doesn't overwrite it...
//    char delimiter = ' ';

//    int count = 0;
//    while (testString.Contains(delimiter))
//    {
//        ReadOnlySpan<char> resultSpan = index != -1 ? inputSpan.Slice(0, index) : inputSpan;

//        //Console.WriteLine($"searching '{testString}' for ' ', count is {count}, testString.Length is {testString.Length}");
//        count++;
//        int index = testString.IndexOf(delimiter);
//        testString = testString.Substring((index + 1)); // just use start index to get remainder
//        //Console.WriteLine($"new testString is '{testString}'");
//    }
//    //Console.ReadLine();
//    return count;


//    return 0;
//}
//int getQtyOfDelimiters_Using_StringSplit(string inputString)
//{
//    return 0;

//}





#region ShutdownTasks
// // ------------------------------------------------------------------------
// // End of Code, wait for user to press enter, and clear background
// Console.ReadLine();  // redundant since in 3rd part user already asked if they want to quit etc
// AnsiConsole.Clear();
//
#endregion


