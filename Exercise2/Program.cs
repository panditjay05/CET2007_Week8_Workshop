using System;
using System.Collections.Generic;
using Exercise1;

namespace PatientTriageSystem
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Patient Triage System - Exercise 2 ===");

            // Exercise 1: Create a list of patients
            List<Patient> patients = new List<Patient>();

            // Add sample patients from Exercise 1
            patients.Add(new Patient(101, "Alice", 4));
            patients.Add(new Patient(205, "Lona", 2));
            patients.Add(new Patient(302, "Sara", 5));

            // Display initial patient list
            Console.WriteLine("\nInitial Patient List:\n");

            foreach (Patient patient in patients)
            {
                Console.WriteLine(patient);
            }

            // Exercise 2 - Part 1: Linear Search
            Console.Write("\nEnter a patient name to search: ");
            string searchName = Console.ReadLine();

            bool found = false;

            foreach (Patient patient in patients)
            {
                if (patient.Name.Equals(searchName,
                    StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine("Patient found: " + patient);
                    found = true;
                    break;
                }
            }

            if (!found)
            {
                Console.WriteLine("Patient not found.");
            }

            static void BubbleSort(List<Patient> patients)
            {
                int n = patients.Count;
                for (int i = 0; i < n - 1; i++)
                {
                    for (int j = 0; j < n - i - 1; j++)
                    {
                        if (patients[j].Id > patients[j + 1].Id)
                        {
                            // Swap patients[j] and patients[j + 1]
                            Patient temp = patients[j];
                            patients[j] = patients[j + 1];
                            patients[j + 1] = temp;
                        }
                    }
                }
            }


            // Display sorted list
            foreach (Patient patient in patients)
            {
                Console.WriteLine(patient);
            }

            // Exercise 2 - Part 3: Add a new patient
            Console.WriteLine("\nAdd a new patient");

            Console.Write("Enter Id: ");
            int id = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter Name: ");
            string name = Console.ReadLine();

            Console.Write("Enter Severity (1-5): ");
            int severity = Convert.ToInt32(Console.ReadLine());

            // Reuse Patient class from Exercise 1
            Patient newPatient = new Patient(id, name, severity);

            patients.Add(newPatient);

            // Display updated patient list
            Console.WriteLine("\nUpdated patient list:\n");

            foreach (Patient patient in patients)
            {
                Console.WriteLine(patient);
            }

            Console.ReadLine();
        }
    }
}