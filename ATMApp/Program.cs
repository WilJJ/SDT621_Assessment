using System;

namespace SimpleATM
{
    class Program
    {
        static void Main(string[] args)
        {
            // ===============================
            // CTU SIMPLE ATM SYSTEM
            // ===============================

            // Greeting - ask user for name
            Console.WriteLine("===== CTU SIMPLE ATM SYSTEM =====");
            Console.WriteLine();
            Console.Write("HI , WHAT IS YOUR NAME?\n");
            string name = Console.ReadLine();

            // Welcome message
            Console.WriteLine();
            Console.WriteLine($"WELCOME {name.ToUpper()}!");

            // Ask user to enter account balance
            Console.Write("Enter account balance: ");
            double balance;

            // Validate account balance input
            while (!double.TryParse(Console.ReadLine(), out balance) || balance <= 0)
            {
                Console.WriteLine("Invalid balance! Please enter a valid amount greater than 0.");
                Console.Write("Enter account balance: ");
            }

            // Ask user to enter withdrawal amount
            Console.Write("Enter withdrawal amount: ");
            double withdrawal;

            // Validate withdrawal input
            while (!double.TryParse(Console.ReadLine(), out withdrawal) || withdrawal <= 0)
            {
                Console.WriteLine("Invalid amount! Please enter a valid number greater than 0.");
                Console.Write("Enter withdrawal amount: ");
            }

            // Check if withdrawal amount exceeds balance
            if (withdrawal > balance)
            {
                Console.WriteLine();
                Console.WriteLine("Insufficient balance! Transaction cancelled.");
            }
            else
            {
                // Deduct withdrawal from balance
                balance -= withdrawal;

                // Display success message
                Console.WriteLine();
                Console.WriteLine("Withdrawal successful!");

                // Display updated balance with 2 decimal places
                Console.WriteLine($"Updated Balance: {balance:0.00}");

                // Display transaction time
                Console.WriteLine($"Transaction Time: {DateTime.Now:dd MMM yyyy HH:mm:ss}");
            }

            // Keep console open
            Console.WriteLine();
            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }
    }
}