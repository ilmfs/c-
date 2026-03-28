using System;

namespace two
{
    internal class Program
    {
        static string GetStudentGrade(int marks)
        {
            if (marks >= 90) return "A";
            if (marks >= 80) return "B";
            if (marks >= 70) return "C";
            if (marks >= 60) return "D";
            return "F";
        }
        static string GetStudentGrade(double marks)
        {
            if (marks >= 90) return "A";
            if (marks >= 80) return "B";
            if (marks >= 70) return "C";
            if (marks >= 60) return "D";
            return "F";
        }
        static void Main(string[] args)
        {
            Console.WriteLine(GetStudentGrade(85));    
            Console.WriteLine(GetStudentGrade(89.5));  
        }
    }
}
