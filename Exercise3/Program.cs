
using System;
using System.Collections.Generic;
using Exercise1;

namespace PatientTriageSystem
{
    class Program
    {
        // Bubble Sort by ID (ascending)
        static void BubbleSort(List<Patient> patients)
        {
            int n = patients.Count;

            for (int i = 0; i < n - 1; i++)
            {
                for (int j = 0; j < n - i - 1; j++)
                {
                    if (patients[j].Id > patients[j + 1].Id)
                    {
                        // Swap patients
                        Patient temp = patients[j];
                        patients[j] = patients[j + 1];
                        patients[j + 1] = temp;
                    }
                }
            }
        }

        static void Main(string[] args)
        {
            Console.WriteLine("=== Patient Triage System - Exercise 3 ===");

            // Create a list of patients
            List<Patient> patients = new List<Patient>();

            // Add sample patients from Exercise 2
            patients.Add(new Patient(101, "Alice", 4));
            patients.Add(new Patient(205, "Lona", 2));
            patients.Add(new Patient(302, "Sara", 5));

            // Display initial patient list
            Console.WriteLine("\nInitial Patient List:\n");

            foreach (Patient patient in patients)
            {
                Console.WriteLine(patient);
            }

            // Exercise 3 - Part 1: Bubble Sort by ID
            Console.WriteLine("\nSorting patients by ID (Bubble Sort)...");

            BubbleSort(patients);

            // Display patients sorted by ID
            foreach (Patient patient in patients)
            {
                Console.WriteLine(patient);
            }

            // Exercise 3 - Part 2: Binary Search by ID
            Console.Write("\nEnter an ID to search (Binary Search): ");

            int searchId = Convert.ToInt32(Console.ReadLine());

            int low = 0;
            int high = patients.Count - 1;
            bool found = false;

            // Binary Search: O(log n)
            // The list must be sorted by ID before searching
            while (low <= high)
            {
                int mid = low + (high - low) / 2;

                if (patients[mid].Id == searchId)
                {
                    Console.WriteLine("Found: " + patients[mid]);
                    found = true;
                    break;
                }
                else if (patients[mid].Id < searchId)
                {
                    low = mid + 1;
                }
                else
                {
                    high = mid - 1;
                }
            }

            if (!found)
            {
                Console.WriteLine("Patient not found.");
            }

            // Exercise 3 - Part 3: Insertion Sort by Severity
            Console.WriteLine(
                "\nSorting patients by Severity (Insertion Sort, high to low)...");

            // Insertion Sort: O(n²)
            // Highest severity appears first
            for (int i = 1; i < patients.Count; i++)
            {
                Patient key = patients[i];
                int j = i - 1;

                while (j >= 0 && patients[j].Severity < key.Severity)
                {
                    patients[j + 1] = patients[j];
                    j--;
                }

                patients[j + 1] = key;
            }

            // Display patients sorted by Severity
            Console.WriteLine(
                "\nPatients sorted by Severity (Highest to Lowest):\n");

            foreach (Patient patient in patients)
            {
                Console.WriteLine(patient);
            }

            Console.WriteLine("\nExercise 3 Completed!");

            Console.ReadLine();
        }
    }
}
