/*5.1.Given an integer x, return true if x is a palindrome, and false otherwise.

Example 1:

Input: x = 121

Output: true

Explanation: 121 reads as 121 from left to right and from right to left.

Example 2:

Input: x = -121

Output: false

Explanation: From left to right, it reads -121. From right to left, it becomes 121-. Therefore it is not a palindrome.*/
using System;

// Test data

Console.WriteLine(IsPalindrome(121));
Console.WriteLine(IsPalindrome(-121));

// Create method to determine whether a number is a palindrome

static bool IsPalindrome(int x)
{
    // Negative numbers cannot be palindromes

    if (x < 0)
    {
        return false;
    }

    // Save original number for comparison

    int oldX = x;

    // Store reversed number

    int newX = 0;

    // Reverse the number one digit at a time

    while (x > 0)
    {
        // Get the last digit

        int remainder = x % 10;

        // Shift the current number left and add the new digit

        newX = newX * 10 + remainder;

        // Remove the last digit from the original number

        x = x / 10;
    }

    // Return true if the reversed number matches the original

    return oldX == newX;
}