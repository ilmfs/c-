namespace one
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double a = 3.14;
            double b = 51.2;

            double x = Math.Round((a/2+b/2));
            Console.WriteLine($"{a}/2+{b}/2={(a / 2 + b / 2):F3}");
        }
    }
}
