using Exercise1;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("=== Patient Triage System - Exercise 1 ===");

        // Create a list to store patients
        List<Patient> patients = new List<Patient>();

        // Add sample patients
        patients.Add(new Patient(101, "Alice", 4));
        patients.Add(new Patient(205, "Lona", 2));
        patients.Add(new Patient(302, "Sara", 5));

        // Display all patients
        Console.WriteLine("\nInitial Patient List:");

        foreach (Patient patient in patients)
        {
            Console.WriteLine(patient);
        }
    }
}