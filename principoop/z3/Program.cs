namespace z3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("введите A (-5 до 5): ");
            double A = double.Parse(Console.ReadLine());
            Console.Write("введите N (1 до 10): ");
            int N = int.Parse(Console.ReadLine());
            double s = 1;
            for (int i = 1; i <= N; i++)
            {
                s = s * A;
                Console.WriteLine(s.ToString("F4"));
            }
        }
    }
}
