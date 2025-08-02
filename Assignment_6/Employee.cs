using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_6
{
    public class Employee
    {

        string gender;

        public int Id { get; set; }
        public string Name { get; set; }

        public string Gender {
        get { return gender; }
        set { if(value == "F" || value == "M")
            {gender = value;} 
        else{ Console.WriteLine("enter F or"); }}
        }            
        public security_privileges Security_level {get; set; }
        public double Salary { get; set; }
        public DateTime HireDate { get; set; }


        public enum security_privileges {
            guest, Developer, secretary , DBA
        }

        public override string ToString()
        {
            return
        $@"Employee Info:
        ID: {Id}
        Name: {Name}
        Gender: {Gender}
        Security Level: {Security_level}
        Salary: {Salary:C}
        Hire Date: {HireDate:yyyy-MM-dd}";
        }



    }
}
