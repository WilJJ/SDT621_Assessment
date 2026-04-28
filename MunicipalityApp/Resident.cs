using System;

public class Resident
{
    // Properties to store resident details
    public string Name { get; set; }
    public string Address { get; set; }
    public string AccountNumber { get; set; }
    public double MonthlyUsage { get; set; }

    // Constructor to initialize resident object
    public Resident(string name, string address, string accountNumber, double usage)
    {
        Name = name;
        Address = address;
        AccountNumber = accountNumber;
        MonthlyUsage = usage;
    }
}