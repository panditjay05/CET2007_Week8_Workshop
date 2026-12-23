
using System;

namespace Exercise1
{
    public class Patient : IComparable<Patient>
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Severity { get; set; }

        public Patient(int id, string name, int severity, bool v = false)
        {
            Id = id;
            Name = name;
            Severity = severity;
        }

        // Exercise 4: Compare patients by Name
        public int CompareTo(Patient other)
        {
            if (other == null)
                return 1;

            return string.Compare(
                this.Name,
                other.Name,
                StringComparison.OrdinalIgnoreCase);
        }

        public override string ToString()
        {
            return "ID: " + Id +
                   ", Name: " + Name +
                   ", Severity: " + Severity;
        }
    }
}
