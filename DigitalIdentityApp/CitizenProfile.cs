using System;

public class CitizenProfile
{
    public string FullName { get; set; }
    public string IDNumber { get; set; }
    public int Age { get; set; }
    public string CitizenshipStatus { get; set; }

    // Constructor initializes values and calculates age
    public CitizenProfile(string name, string id, string status)
    {
        FullName = name;
        IDNumber = id;
        CitizenshipStatus = status;
        Age = CalculateAge();
    }

    // Extract birth date from ID and calculate age
    private int CalculateAge()
    {
        string yy = IDNumber.Substring(0, 2);
        string mm = IDNumber.Substring(2, 2);
        string dd = IDNumber.Substring(4, 2);

        int year = int.Parse(yy);
        int currentYear = DateTime.Now.Year % 100;

        // Determine century
        int fullYear = (year <= currentYear) ? 2000 + year : 1900 + year;

        DateTime birthDate = new DateTime(fullYear, int.Parse(mm), int.Parse(dd));

        int age = DateTime.Now.Year - birthDate.Year;

        if (DateTime.Now < birthDate.AddYears(age))
            age--;

        return age;
    }

    // Validate ID
    public string ValidateID()
    {
        if (IDNumber.Length != 13)
            return "Invalid ID: Must be 13 digits";

        if (!long.TryParse(IDNumber, out _))
            return "Invalid ID: Must be numeric";

        if (Age < 0 || Age > 120)
            return "Invalid ID: Age out of range";

        return $"Valid ID. Citizen is {Age} years old.";
    }
}