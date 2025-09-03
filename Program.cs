// See https://aka.ms/new-console-template for more information

// Write a C# program to find the largest value in an array of n numbers. Return the index and the value.

// You may not use any built-in methods.

// Test Data :

// Input the 1st number :25

// Input the 2nd number :63

// Input the 3rd number :10

// Expected Output :

// The 2nd Number is the greatest among three

using System;

class LargestNumberCheck
{
    static void Main()
    {
        Console.Write("Input the number of elements to be stored in the array: ");
        int n = Convert.ToInt32(Console.ReadLine());
        if (n <= 0)
        {
            Console.WriteLine("Array must have at least one element.");
            return;
        }

        int[] numbers = new int[n];

        for (int i = 0; i < n; i++)
        {
            Console.Write($"Input the {ToOrdinal(i + 1)} number: ");
            numbers[i] = Convert.ToInt32(Console.ReadLine());
        }

        int maxIndex = 0;
        int maxValue = numbers[0];

        for (int i = 1; i < numbers.Length; i++)
        {
            if (numbers[i] > maxValue)
            {
                maxValue = numbers[i];
                maxIndex = i;
            }
        }

        Console.WriteLine($"\nThe {ToOrdinal(maxIndex + 1)} number is the greatest among {n}: {maxValue}");
        // If you also want the raw array index:
        Console.WriteLine($"(Index: {maxIndex}, Value: {maxValue})");
    }

    // C#-7-compatible ordinal helper (no switch expressions)
    static string ToOrdinal(int number)
    {
        int rem100 = number % 100;
        if (rem100 >= 11 && rem100 <= 13) return number + "th";

        switch (number % 10)
        {
            case 1: return number + "st";
            case 2: return number + "nd";
            case 3: return number + "rd";
            default: return number + "th";
        }
    }
}
