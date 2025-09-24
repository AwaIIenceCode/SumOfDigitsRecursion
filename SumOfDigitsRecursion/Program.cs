using System;

class MyClass
{
    /// <summary>
    /// Method that calculates the sum of the digits of a number recursively
    /// </summary>
    static int SumDigitsNumberRecursion(int userNumber)
    { 
        if (userNumber == 0) return 0;

        return (userNumber % 10) + SumDigitsNumberRecursion(userNumber / 10);
    }

    static void Main()
    {
        Console.Write("Enter the number for find sum of the digits -> ");
        if (!int.TryParse(Console.ReadLine(), out int userNumber)) { Console.WriteLine("Must be a number, bro!"); return; }

        int sumOfDigitsNumber =  SumDigitsNumberRecursion(userNumber); 
        Console.WriteLine($"Sum digits in number {userNumber} is {sumOfDigitsNumber}");
    }
}