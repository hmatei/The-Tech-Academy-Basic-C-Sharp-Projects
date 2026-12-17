using System;


// Contains overloaded methods for performing calculations
// on integers, decimals, and strings.
public class MathOperations
{
    // Increases the supplied integer by 10.
    public int Calculate(int number)
    {
        return number + 10;
    }

    // Doubles the decimal value and converts the result
    // to an integer by removing any fractional portion.
    public int Calculate(decimal number)
    {
        return (int)(number * 2);
    }

    // Performs a calculation on a numeric string.
    public int Calculate(string number)
    {
        // Stores the integer obtained from the string.
        int value;

        // Checks whether the string contains a valid integer
        // before subtracting 5 from its value.
        if (int.TryParse(number, out value))
        {
            return value - 5;
        }

        // Return a default value of 0 if conversion fails.
        return 0;
    }
}