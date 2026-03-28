namespace three
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double x = 5.2;
            double b = Math.Pow(x * x + 5, 2);
            double sinus = Math.Pow(Math.Sin(b),3);
            double sqrtt = Math.Sqrt(x / 4);
            double y = sinus - sqrtt;
            Console.WriteLine(y);
        }
    }
}
