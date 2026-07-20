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
using System;

using ArrayProcessingClassNamepace;
using SpectrePreloadedNamespace;

SpectrePreloaded.StartupPanel("Assignment 3.4", "Array Search and replace 1,1 with 0,0");

SpectrePreloaded.HighlightMethod("Method 1", "while loop, primitive testing/processing");





ArrayProcessingClass iObj = new();

while (true)
{ 
    iObj.ResetArray();
    iObj.PrintArray();
    if (iObj.ProcessChange())
        Console.Beep(); // beep if modified integer array
    iObj.PrintArray();

    if (SpectrePreloaded.DoesUserWantToQuit('q'))
    {
        break;
    }
}




SpectrePreloaded.ShutdownTasks(doReadline: false, doClear: false);