using System;

namespace three
{
    internal class Program
    {
        static void Sum(in int a, in int b, out int result)
        {
            result = a + b;
        }
        static void Sum(in double a, in double b, out double result)
        {
            result = a + b;
        }
        static void Main(string[] args)
        {
            int x1 = 5, x2 = 10;
            Sum(in x1, in x2, out int sumInt);
            Console.WriteLine(sumInt);
            double y1 = 2.5, y2 = 3.5;
            Sum(in y1, in y2, out double sumDouble);
            Console.WriteLine(sumDouble);
        }
    }
}
