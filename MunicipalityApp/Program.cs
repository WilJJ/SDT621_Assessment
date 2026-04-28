using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== Welcome to Emfuleni Municipality Service Desk ===");

        List<Resident> residents = new List<Resident>();
        UtilitiesManager manager = new UtilitiesManager();

        // Residents
        Console.Write("How many residents do you want to register? ");
        int resCount = int.Parse(Console.ReadLine());

        for (int i = 0; i < resCount; i++)
        {
            Console.WriteLine($"\n--- Resident {i + 1} ---");

            Console.Write("Name: ");
            string name = Console.ReadLine();

            Console.Write("Address: ");
            string address = Console.ReadLine();

            Console.Write("Account Number: ");
            string acc = Console.ReadLine();

            Console.Write("Monthly Utility Usage (kWh or litres): ");
            double usage = double.Parse(Console.ReadLine());

            residents.Add(new Resident(name, address, acc, usage));
        }

        // Requests
        Console.Write("\nHow many service requests do you want to log? ");
        int reqCount = int.Parse(Console.ReadLine());

        for (int i = 0; i < reqCount; i++)
        {
            Console.WriteLine($"\n--- Service Request {i + 1} ---");

            Console.Write($"Select resident number (1 to {residents.Count}): ");
            int resIndex = int.Parse(Console.ReadLine()) - 1;

            Console.Write("Request Type (e.g. Water Outage, Burst Pipe): ");
            string type = Console.ReadLine();

            int priority;
            do
            {
                Console.Write("Priority Level (1-5): ");
                priority = int.Parse(Console.ReadLine());
            } while (priority < 1 || priority > 5);

            int severity;
            do
            {
                Console.Write("Severity Level (1-10): ");
                severity = int.Parse(Console.ReadLine());
            } while (severity < 1 || severity > 10);

            Console.Write("Estimated Resolution Hours: ");
            int hours = int.Parse(Console.ReadLine());

            manager.AddRequest(new ServiceRequest(type, priority, severity, hours, residents[resIndex]));
        }

        // Process + Output
        manager.ProcessRequests();
    }
}