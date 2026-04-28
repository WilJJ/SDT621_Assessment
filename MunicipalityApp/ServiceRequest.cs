using System;

public class ServiceRequest
{
    public string RequestType { get; set; }
    public int PriorityLevel { get; set; }
    public int SeverityLevel { get; set; }
    public int EstimatedHours { get; set; }
    public Resident Resident { get; set; }

    public ServiceRequest(string type, int priority, int severity, int hours, Resident resident)
    {
        RequestType = type;
        PriorityLevel = priority;
        SeverityLevel = severity;
        EstimatedHours = hours;
        Resident = resident;
    }

    // Urgency Score
    public int CalculateUrgency()
    {
        return PriorityLevel * SeverityLevel;
    }

    // Adjusted Resolution Time (like your output)
    public int AdjustedResolution()
    {
        return EstimatedHours + (SeverityLevel / 2);
    }

    // Household Impact Score
    public double HouseholdImpact()
    {
        return Resident.MonthlyUsage * 0.8;
    }
}