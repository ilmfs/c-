namespace three
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double a = 2.1;
            double z1 = 1 - 1 / 4 * Math.Pow(Math.Sin(2 * a), 2) + Math.Cos(2 * a);
            double z2 = Math.Pow(Math.Cos(a), 2) + Math.Pow(Math.Cos(a), 4);
            Console.WriteLine(z1);
            Console.WriteLine(z2);
        }
    }
}
