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
//
//---------------------------------------------------------------------
using Spectre.Console;
using System;

#region StartupTasks
// Clearscreen and Welcome message using Spectre.Console
AnsiConsole.Clear();
AnsiConsole.Write(new Panel("[gray]Assignment 3.1: StringBuilder to return even numbers[/]").BorderColor(Color.MediumVioletRed));
#endregion







// step 1 define an array of digits, to increase likelihood of 1,1, use digits 1-5 only
int[] randomNumbers = new int[40];
Random random = new Random();

for (int i = 0; i < randomNumbers.Length; i++)
{
    randomNumbers[i] = random.Next(1, 6); // 1 is inclusive, 6 is exclusive
}



//Console.WriteLine( string.Join(", ", randomNumbers) );
AnsiConsole.MarkupLine($"\n\n[red on white]Method 1:[/]");
Console.WriteLine( string.Join(", ", randomNumbers) );

int changedLocation = -1;
if (randomNumbers.Length >= 2) {
    int i = 0;
    while (i + 1 < randomNumbers.Length)
    {
        // //Console.Write($"testing randomNumbers[{i},{i + 1}]: {randomNumbers[i]},{randomNumbers[i + 1]}");
        //string inspectingElements = $"{randomNumbers[i]}, {randomNumbers[i + 1]}";
        //AnsiConsole.Markup($"testing randomNumbers[[{i},{i + 1}]]: "); // use double brackets to print single brackets in sceptre
        if ( i+1 < randomNumbers.Length) // only proceed if the next element exists
        {
            if (1 == randomNumbers[i] && 1 == randomNumbers[i+1]) {
                //AnsiConsole.Markup($"[green]{inspectingElements}[/]");
                changedLocation = i;
                randomNumbers[i] = 0;
                randomNumbers[i+1] = 0;
                //AnsiConsole.Markup(" ****"); 
                Console.Beep();
                break;
            } 
            else
            {
                //AnsiConsole.Markup($"[gray]{inspectingElements}[/]");
            }
        }
        i++;
        //Console.WriteLine();
    }
}
else
{
    Console.WriteLine("Error: unable to process randomNumbers - it is less than 1 element long.");
}
////int[] outputNumbers = processDigitArray(randomNumbers);
////Console.WriteLine($"\n\nOutput: {string.Join(", ", randomNumbers)}");
//AnsiConsole.MarkupLine($"\n\nOutput: [green]{string.Join(", ", randomNumbers)}[/]"); //outputNumbers}[/]");

if (changedLocation != -1)
{
    //print up to changedLocation in white, print 2 0s in green, then remainder in white
    for (int i = 0; i < randomNumbers.Length; i++)
    {
        // print element
        if (i == changedLocation || i == changedLocation + 1)
        {
            AnsiConsole.Markup($"[green]{randomNumbers[i].ToString()}[/]");
        }
        else
        {
            Console.Write($"{randomNumbers[i].ToString()}");
        }
        // print comma if not at the end
        if (i < randomNumbers.Length - 1)
        {
            AnsiConsole.Markup(", ");
        }
    }
    Console.WriteLine();
}
else
{
    Console.WriteLine("No 1,1 sequence found in randomNumbers.");
}



//int[] processDigitArray(int[] inputArray)
//{
//    int[] outputArray = new int[inputArray.Length];
//}































#region ShutdownTasks
// // ------------------------------------------------------------------------
// // End of Code, wait for user to press enter, and clear background
// Console.ReadLine();  // redundant since in 3rd part user already asked if they want to quit etc
// AnsiConsole.Clear();
//
#endregion




