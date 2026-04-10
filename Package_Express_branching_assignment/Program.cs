using System;

namespace Package_Express_branching_assignment
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Display the welcome message exactly as required
            Console.WriteLine("Welcome to Package Express. Please follow the instructions below.");

            // Prompt the user to enter the package weight
            Console.WriteLine("Please enter the package weight:");

            // Read user input from console and convert it to a decimal value
            decimal weight = Convert.ToDecimal(Console.ReadLine());

            // Check if the package is too heavy (greater than 50)
            if (weight > 50)
            {
                // Display error message and terminate the program early
                Console.WriteLine("Package too heavy to be shipped via Package Express. Have a good day.");
                return; // Ends execution of the program
            }

            // Prompt the user to enter the package width
            Console.WriteLine("Please enter the package width:");

            // Read and convert the width input
            decimal width = Convert.ToDecimal(Console.ReadLine());

            // Prompt the user to enter the package height
            Console.WriteLine("Please enter the package height:");

            // Read and convert the height input
            decimal height = Convert.ToDecimal(Console.ReadLine());

            // Prompt the user to enter the package length
            Console.WriteLine("Please enter the package length:");

            // Read and convert the length input
            decimal length = Convert.ToDecimal(Console.ReadLine());

            // Calculate the total dimensions by adding width, height, and length
            decimal dimensionTotal = width + height + length;

            // Check if the total dimensions exceed the allowed limit (greater than 50)
            if (dimensionTotal > 50)
            {
                // Display error message and terminate the program early
                Console.WriteLine("Package too big to be shipped via Package Express.");
                return; // Ends execution of the program
            }

            // Calculate the shipping quote:
            // Step 1: Multiply width, height, and length together
            decimal volume = width * height * length;

            // Step 2: Multiply the result by the weight
            decimal weightedVolume = volume * weight;

            // Step 3: Divide by 100 to get the final quote
            decimal quote = weightedVolume / 100;

            // Display the result formatted as a currency value with 2 decimal places
            Console.WriteLine("Your estimated total for shipping this package is: $" + quote.ToString("F2"));

            // Thank the user
            Console.WriteLine("Thank you!");
        }
    }
}
