using System;
using System.Collections.Generic;

namespace z2
{
    class Employee
    {
        public string Name;
        public string Department;
        public Employee(string name, string department)
        {
            Name = name;
            Department = department;
        }
    }
    static class EmployeeUtils
    {
        public static Employee[] FindEmployeesByDepartment(Employee[] employees, string department)
        {
            List<Employee> result = new List<Employee>();

            for (int i = 0; i < employees.Length; i++)
            {
                if (employees[i].Department == department)
                {
                    result.Add(employees[i]);
                }
            }
            return result.ToArray();
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Employee[] staff =
            {
                new Employee("Анна", "IT"),
                new Employee("Игорь", "HR"),
                new Employee("Мария", "IT"),
            };
            Employee[] it = EmployeeUtils.FindEmployeesByDepartment(staff, "IT");
            Console.WriteLine("cотрудники департамента IT:");
            for (int i = 0; i < it.Length; i++)
            {
                Console.WriteLine(it[i].Name);
            }
        }
    }
}
