using System;

namespace one
{
    internal class Program
    {
        static void DaysBetweenDates(ref int D1, ref int M1, ref int Y1,
                                     ref int D2, ref int M2, ref int Y2)
        {
            DateTime date1 = new DateTime(Y1, M1, D1);
            DateTime date2 = new DateTime(Y2, M2, D2);
            int days = Math.Abs((date2 - date1).Days);
            Console.WriteLine($"между {D1}.{M1}.{Y1} и {D2}.{M2}.{Y2} = {days} дней");
        }
        static void Main(string[] args)
        {
            int d1 = 1, m1 = 1, y1 = 2020;
            int d2 = 10, m2 = 1, y2 = 2020;
            DaysBetweenDates(ref d1, ref m1, ref y1, ref d2, ref m2, ref y2);
            d1 = 28; m1 = 2; y1 = 2020;
            d2 = 1; m2 = 3; y2 = 2020;
            DaysBetweenDates(ref d1, ref m1, ref y1, ref d2, ref m2, ref y2);
            d1 = 15; m1 = 5; y1 = 2019;
            d2 = 15; m2 = 5; y2 = 2020;
            DaysBetweenDates(ref d1, ref m1, ref y1, ref d2, ref m2, ref y2);
        }
    }
}
