using System;

namespace DailyReport
{
    class Program
    {
        static void Main(string[] args)
        {
            //Display the daily report heading.
            Console.WriteLine("The Tech Academy.");
            Console.WriteLine("Student Daily Report.");

            //Ask for the students name.
            Console.WriteLine("What is your name?");
            string studentName = Console.ReadLine();


            //Ask the course the student is on.
            Console.WriteLine("What course are you on?");
            string course = Console.ReadLine();

            //Ask for the current page number the student is on.
            Console.WriteLine("What page number?");
            int pageNumber = Convert.ToInt32(Console.ReadLine());

            //Ask if the student needs help.
            Console.WriteLine("Do you need help with anything? Please answer \"true\" or \"false\".");
            bool needsHelp = Convert.ToBoolean(Console.ReadLine());

            //Ask if the student has any positive experiences to share.
            Console.WriteLine("Were there any positive experiences you'd like to share? Please give specifics.");
            string positiveExperiences = Console.ReadLine();

            //Ask for additional feedback.
            Console.WriteLine("Is there any other feedback you'd like to provide? Please be specific.");
            string feedback = Console.ReadLine();

            //Ask how many hours the student studied today.
            Console.WriteLine("How many hours did you study today?");
            decimal hoursStudied = Convert.ToDecimal(Console.ReadLine());

            //Display a thank you message to the student.
            Console.WriteLine("Thank you for your answers. An Instructor will respond to this shortly. Have a great day!");
        }
    }
}
