using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

public class StudentFileWriter
{
    private readonly string _filePath = "file.data";
    public void WriteSortedStudents(List<Student> students)
    {
        var sorted = students.OrderBy(s => s.Score).ToList();
        using (StreamWriter writer = new StreamWriter(_filePath, false))
        {
            foreach (var s in sorted)
            {
                writer.WriteLine($"{s.Name};{s.Score}");
            }
        }
    }
}
