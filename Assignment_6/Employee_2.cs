using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Assignment_6.Employee;

namespace Assignment_6
{
   public class Employee_2
    {
        public enum SecurityPrivileges
        {
            Guest,
            Developer,
            Secretary,
            DBA,
            FullAccess
        }

        private string gender;
        private double salary;
        public int Id { get; set; }

        public string Name { get; set; }

        public string Gender
        {
            get => gender;
            set
            {
                if (value == "M" || value == "F")
                    gender = value;
                else
                    throw new ArgumentException("Gender must be 'M' or 'F'");
            }
        }

        public SecurityPrivileges SecurityLevel { get; set; }

        public double Salary
        {
            get => salary;
            set
            {
                if (value >= 0)
                    salary = value;
                else
                    throw new ArgumentException("Salary must be non-negative");
            }
        }

        public DateTime HireDate { get; set; }
        public Employee_2() { }
        public Employee_2(int id, string name, string gender, SecurityPrivileges level, double salary, DateTime hireDate)
        {
            Id = id;
            Name = name;
            Gender = gender; // will validate
            SecurityLevel = level;
            Salary = salary; // will validate
            HireDate = hireDate;
        }

        // ToString override
        public override string ToString()
        {
            return $"Employee Info:\n" +
                   $"ID: {Id}\n" +
                   $"Name: {Name}\n" +
                   $"Gender: {Gender}\n" +
                   $"Security Level: {SecurityLevel}\n" +
                   $"Salary: {Salary:C}\n" +
                   $"Hire Date: {HireDate:yyyy-MM-dd}";
        }




    }
}
