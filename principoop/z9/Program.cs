namespace z9
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double A = Math.PI / 3;
            double B = 3 * Math.PI / 2;
            int M = 15;

            double H = (B - A) / M;
            double x = A;

            for (int i = 0; i <= M; i++)
            {
                double y = Math.Cos(x * x);
                Console.WriteLine($"x = {x}   y = {y}");
                x += H;
            }
        }
    }
}
