using System;
using System.Collections.Generic;

namespace z2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var students = new List<Student>()
            {
                new Student("Андрей", 72),
                new Student("Мария", 88),
                new Student("Илья", 60)
            };
            var writer = new StudentFileWriter();
            writer.WriteSortedStudents(students);
            Console.WriteLine("данные записаны в file.data");
            Console.ReadLine();
        }
    }
}
