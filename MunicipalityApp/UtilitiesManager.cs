using System;
using System.Collections.Generic;

public class UtilitiesManager
{
    public List<ServiceRequest> Requests = new List<ServiceRequest>();

    public void AddRequest(ServiceRequest request)
    {
        Requests.Add(request);
    }

    public void ProcessRequests()
    {
        List<ServiceRequest> processed = new List<ServiceRequest>();

        ServiceRequest highest = null;
        int highestUrgency = 0;

        foreach (var req in Requests)
        {
            Console.WriteLine("\n=== Service Report ===");

            Console.WriteLine($"Resident: {req.Resident.Name}");
            Console.WriteLine($"Service Type: {req.RequestType}");

            int urgency = req.CalculateUrgency();
            Console.WriteLine($"Urgency Score: {urgency}");

            Console.WriteLine($"Adjusted Resolution: {req.AdjustedResolution()} hours");

            Console.WriteLine($"Household Impact Score: {req.HouseholdImpact():0.00}");

            processed.Add(req);

            if (urgency > highestUrgency)
            {
                highestUrgency = urgency;
                highest = req;
            }
        }

        // FINAL SUMMARY
        Console.WriteLine("\n=== FINAL MUNICIPAL SUMMARY ===");

        if (highest != null)
        {
            Console.WriteLine($"Highest priority issue:");
            Console.WriteLine($"Resident: {highest.Resident.Name}");
            Console.WriteLine($"Service Type: {highest.RequestType}");
            Console.WriteLine($"Urgency Score: {highest.CalculateUrgency()}");
            Console.WriteLine($"Adjusted Resolution: {highest.AdjustedResolution()} hours");
            Console.WriteLine($"Household Impact Score: {highest.HouseholdImpact():0.00}");
        }

        Console.WriteLine("\nThank you for using the Emfuleni Municipality Service Desk.");
    }
}