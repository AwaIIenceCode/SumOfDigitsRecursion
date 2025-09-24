# SumOfDigitsRecursion

A C# console application that calculates the sum of digits in a number using recursion.

## How to Run
1. Clone the repository: `git clone https://github.com/AwaIIenceCode/SumOfDigitsRecursion.git`
2. Open in Visual Studio or Rider.
3. Build and run the project.
4. Enter a number when prompted to see the sum of its digits.

## Features
- Uses a recursive `SumDigitsNumberRecursion` method to compute the sum of digits (e.g., 123 → 1 + 2 + 3 = 6).
- Handles base case: returns 0 for input 0.
- Includes basic input validation to ensure a valid integer is entered.
- Displays the result in the console.

## Usage Example
Enter the number for find sum of the digits -> 123
Sum digits in number 123 is 6
Enter the number for find sum of the digits -> abc
Must be a number, bro!

## About
This project is a learning exercise to explore recursion in C#. It demonstrates how to break down a number into digits and sum them recursively, building on recursive logic skills.

## Notes
- Recursion may cause stack overflow for very large numbers (e.g., >1000 digits).
- Current implementation assumes integer input; consider enhancing for edge cases.
