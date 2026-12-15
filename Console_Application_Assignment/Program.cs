using System;

class Program
{
    static void Main(string[] args)
    {
        // Takes user input and multiplies it by 50.
        Console.WriteLine("Enter a number to multiply by 50:");
        long number1 = Convert.ToInt64(Console.ReadLine());
        Console.WriteLine(number1 * 50);

        //Takes user input and adds 25 to it.
        Console.WriteLine("Enter a number to add 25 to:");
        int number2 = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine(number2 + 25);

        //Takes user input and divides it by 12.5.
        Console.WriteLine("Enter a number to divide by 12.5:");
        double number3 = Convert.ToDouble(Console.ReadLine());
        Console.WriteLine(number3 / 12.5);

        //Checks if the users number is greater than 50.
        Console.WriteLine("Enter a number to compare if its greater than 50:");
        int number4 = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine(number4 > 50);

        // Divides the users number by 7 and prints the remainder.
        Console.WriteLine("Enter a number to divide by 7:");
        int number5 = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine(number5 % 7);

        // Keeps the console window open.
        Console.ReadLine():;
    }
}