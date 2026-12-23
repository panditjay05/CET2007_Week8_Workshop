using Exercise1;
using System;
using System.Collections.Generic;

namespace Exercise1
{
    internal class Program
    {
        // 1. Show all patients
        static void ShowPatients(List<Patient> patients)
        {
            Console.WriteLine("\n--- PATIENT RECORDS ---");

            if (patients.Count == 0)
            {
                Console.WriteLine("No patients available.");
                return;
            }

            foreach (Patient patient in patients)
            {
                Console.WriteLine(patient);
            }
        }

        // 2. Linear Search by Name
        static void SearchPatientByName(List<Patient> patients)
        {
            Console.Write("\nEnter patient name: ");
            string name = Console.ReadLine();

            bool found = false;

            foreach (Patient patient in patients)
            {
                if (patient.Name.Equals(
                    name, StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine("\nPatient Found!");
                    Console.WriteLine(patient);
                    found = true;
                }
            }

            if (!found)
            {
                Console.WriteLine("Patient not found!");
            }
        }

        // 3. Bubble Sort by ID
        static void BubbleSort(List<Patient> patients)
        {
            int n = patients.Count;

            // Bubble Sort has O(n²) time complexity
            for (int i = 0; i < n - 1; i++)
            {
                for (int j = 0; j < n - i - 1; j++)
                {
                    if (patients[j].Id > patients[j + 1].Id)
                    {
                        Patient temp = patients[j];
                        patients[j] = patients[j + 1];
                        patients[j + 1] = temp;
                    }
                }
            }

            Console.WriteLine("\nPatients sorted by ID!");
            ShowPatients(patients);
        }

        // Bubble Sort for Binary Search
        static void BubbleSortOnly(List<Patient> patients)
        {
            int n = patients.Count;

            for (int i = 0; i < n - 1; i++)
            {
                for (int j = 0; j < n - i - 1; j++)
                {
                    if (patients[j].Id > patients[j + 1].Id)
                    {
                        Patient temp = patients[j];
                        patients[j] = patients[j + 1];
                        patients[j + 1] = temp;
                    }
                }
            }
        }

        // 4. Binary Search by ID
        static void BinarySearch(List<Patient> patients)
        {
            BubbleSortOnly(patients);

            Console.Write("\nEnter patient ID: ");
            int id = Convert.ToInt32(Console.ReadLine());

            int left = 0;
            int right = patients.Count - 1;
            bool found = false;

            // Binary Search has O(log n) time complexity
            while (left <= right)
            {
                int mid = left + (right - left) / 2;

                if (patients[mid].Id == id)
                {
                    Console.WriteLine("\nPatient Found!");
                    Console.WriteLine(patients[mid]);
                    found = true;
                    break;
                }
                else if (patients[mid].Id < id)
                {
                    left = mid + 1;
                }
                else
                {
                    right = mid - 1;
                }
            }

            if (!found)
            {
                Console.WriteLine("\nPatient not found!");
            }
        }

        // 5. Insertion Sort by Severity
        static void InsertionSort(List<Patient> patients)
        {
            // Highest severity appears first
            for (int i = 1; i < patients.Count; i++)
            {
                Patient key = patients[i];
                int j = i - 1;

                while (j >= 0 &&
                       patients[j].Severity < key.Severity)
                {
                    patients[j + 1] = patients[j];
                    j--;
                }

                patients[j + 1] = key;
            }

            Console.WriteLine("\nPatients sorted by Severity!");
            ShowPatients(patients);
        }

        // 6. Built-in Sort using IComparable
        static void SortByName(List<Patient> patients)
        {
            patients.Sort();

            Console.WriteLine("\nPatients sorted by Name!");
            ShowPatients(patients);
        }

        // 7. Add new patient
        static void AddPatient(List<Patient> patients)
        {
            Console.Write("\nEnter Patient ID: ");
            int id = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter Patient Name: ");
            string name = Console.ReadLine();

            Console.Write("Enter Severity: ");
            int severity = Convert.ToInt32(Console.ReadLine());

            Console.Write("Has the record been read? (true/false): ");
            bool isRead = Convert.ToBoolean(Console.ReadLine());

            Patient newPatient = new Patient(
                id, name, severity, isRead);

            patients.Add(newPatient);

            Console.WriteLine("\nPatient added successfully!");

            ShowPatients(patients);
        }

        // Main Method
        static void Main(string[] args)
        {
            // Create patient list
            List<Patient> patients = new List<Patient>();

            // Add sample patients
            patients.Add(new Patient(103, "Ritesh", 3, false));
            patients.Add(new Patient(101, "Ram", 5, false));
            patients.Add(new Patient(102, "Sita", 2, true));
            patients.Add(new Patient(104, "Hari", 4, false));

            int choice;

            // Menu-driven system
            do
            {
                Console.WriteLine("\n==================================");
                Console.WriteLine("       PATIENT TRIAGE SYSTEM");
                Console.WriteLine("==================================");

                Console.WriteLine("1. Show all patients");
                Console.WriteLine("2. Search patient by Name (Linear Search)");
                Console.WriteLine("3. Sort by ID (Bubble Sort)");
                Console.WriteLine("4. Search patient by ID (Binary Search)");
                Console.WriteLine("5. Sort by Severity (Insertion Sort)");
                Console.WriteLine("6. Sort by Name (Built-in Sort)");
                Console.WriteLine("7. Add new Patient");
                Console.WriteLine("0. Exit");

                Console.Write("\nEnter your choice: ");

                if (!int.TryParse(Console.ReadLine(), out choice))
                {
                    Console.WriteLine("Invalid input! Enter a number.");
                    choice = -1;
                    continue;
                }

                switch (choice)
                {
                    case 1:
                        ShowPatients(patients);
                        break;

                    case 2:
                        SearchPatientByName(patients);
                        break;

                    case 3:
                        BubbleSort(patients);
                        break;

                    case 4:
                        BinarySearch(patients);
                        break;

                    case 5:
                        InsertionSort(patients);
                        break;

                    case 6:
                        SortByName(patients);
                        break;

                    case 7:
                        AddPatient(patients);
                        break;

                    case 0:
                        Console.WriteLine(
                            "\nThank you for using Patient Triage System!");
                        break;

                    default:
                        Console.WriteLine(
                            "\nInvalid choice! Please try again.");
                        break;
                }

            } while (choice != 0);
        }
    }
}