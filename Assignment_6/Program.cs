using System.Net.Http.Headers;
using static Assignment_6.Employee;
using static Assignment_6.Employee_2;

namespace Assignment_6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region PART_1
            //Employee emp = new Employee
            //{
            //    Id = 1,
            //    Name = "Kero Ashraf",
            //    Gender = "M",
            //    Security_level = security_privileges.Developer,
            //    Salary = 12000.75,
            //    HireDate = new DateTime(2022, 6, 1)
            //};

            //Console.WriteLine(emp);
            #endregion
            #region PART_2
            //Hiring_Date hiring_Date = new Hiring_Date(12,10,2004);
            //Console.WriteLine(hiring_Date.ToString()); 
            #endregion
            #region PART_3
            //Employee_2[] EmpArr = new Employee_2[3];

            //try
            //{
            //    EmpArr[0] = new Employee_2(1, "Ahmed Yasser", "M", SecurityPrivileges.DBA, 15000, new DateTime(2020, 6, 1));
            //    EmpArr[1] = new Employee_2(2, "Laila Adel", "F", SecurityPrivileges.Guest, 6000, new DateTime(2023, 3, 15));
            //    EmpArr[2] = new Employee_2(3, "Omar Gamal", "M", SecurityPrivileges.FullAccess, 20000, new DateTime(2019, 1, 10));

            //    foreach (var emp in EmpArr)
            //    {
            //        Console.WriteLine(emp);
            //        Console.WriteLine("-----------------------");
            //    }
            //}
            //catch (ArgumentException ex)
            //{
            //    Console.WriteLine("Input Error: " + ex.Message);
            //}

            #endregion
            #region PART_4
            //Employee_2[] EmpArr = new Employee_2[3];
            //// here i will add emps

            //int boxingCount = 0;

            //Array.Sort(EmpArr, (e1, e2) =>
            //{
            //    boxingCount++;
            //    return e1.HireDate.CompareTo(e2.HireDate);
            //});

            //foreach (Employee_2 emp in EmpArr)
            //{
            //    Console.WriteLine(emp);
            //}

            //Console.WriteLine($"Number of comparisons (simulated boxing): {boxingCount}");
            //the unboxingcount =0 because Boxing happens when a value type like a struct is converted to an object.
            //But since I’m using a class, which is already a reference type, no boxing happened when I used Array.Sort.
            #endregion
            #region PART_5
            //How Inheritance Simplifies the Design:
            //You avoid repeating common properties(Title, Author, ISBN) by putting them in the Book base class.
            //You extend functionality in child classes without modifying the base class.
            //Scalability If you want to add a new type of book(like AudioBook), you don’t need to rewrite shared logic — just inherit from Book.
            #endregion

        }
    }
}
