using System.Text.RegularExpressions;

namespace z10
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("введите время (чч:мм): ");
            string input = Console.ReadLine();
            string pattern = @"^(?:[01]\d|2[0-3]):[0-5]\d$";
            if (Regex.IsMatch(input, pattern))
                Console.WriteLine("строка является корректным временем.");
            else
                Console.WriteLine("строка не является корректным временем.");
        }
    }
}
