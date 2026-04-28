using System;

// Main class for the Student Marks Application
class Program
{
    // Entry point of the program
    static void Main()
    {
        // Ask user to enter the student's name
        Console.Write("Enter student name: ");
        string name = Console.ReadLine();

        // Get and validate the three subject marks
        double m1 = GetMark("Enter mark 1: ");
        double m2 = GetMark("Enter mark 2: ");
        double m3 = GetMark("Enter mark 3: ");

        // Calculate total marks
        double total = m1 + m2 + m3;

        // Calculate average marks
        double avg = total / 3;

        // Determine PASS or FAIL based on average
        // Rule: Average >= 50 = PASS
        string result = avg >= 50 ? "PASS" : "FAIL";

        // Display the final student report
        Console.WriteLine("\n--- Student Results ---");
        Console.WriteLine($"Name: {name}");
        Console.WriteLine($"Total: {total}");
        Console.WriteLine($"Average: {avg:F2}"); // F2 formats to 2 decimal places
        Console.WriteLine($"Result: {result}");
    }

    // Method to validate numeric input for marks
    static double GetMark(string msg)
    {
        double mark;

        // Keep asking until valid numeric input is entered
        while (true)
        {
            // Display the message passed into the method
            Console.Write(msg);

            // TryParse checks if input is a valid number
            if (double.TryParse(Console.ReadLine(), out mark))
                return mark; // Return valid mark

            // Error message if invalid input
            Console.WriteLine("Invalid input! Please enter a numeric value.");
        }
    }
}