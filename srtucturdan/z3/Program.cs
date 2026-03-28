namespace z3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("введите N(<10):");
            int N = int.Parse(Console.ReadLine());
            Console.Write("введите a:");
            int a = int.Parse(Console.ReadLine());
            Console.Write("введите b:");
            int b = int.Parse(Console.ReadLine());
            int[,] m = new int[N, N];
            Random r = new Random();
            for (int i = 0; i < N; i++)
            {
                for (int j = 0; j < N; j++)
                {
                    m[i, j] = r.Next(a, b + 1);
                }
            }
            Console.WriteLine("матрица:");
            for (int i = 0; i < N; i++)
            {
                for (int j = 0; j < N; j++)
                {
                    Console.Write(m[i, j]);
                }
                Console.WriteLine();
            }
            int sum = 0;
            for (int i = 0; i < N; i++)
            {
                for (int j = 0; j < N; j++)
                {
                    if (m[i, j] > 0)
                        sum += m[i, j] * m[i, j];
                }
            }
            Console.WriteLine("сумма квадратов положительных чисел: " + sum);
            Console.WriteLine("суммы строк:");
            for (int i = 0; i < N; i++)
            {
                int sumel = 0;
                for (int j = 0; j < N; j++)
                {
                    sumel += m[i, j];
                }
                Console.WriteLine($"строка {i + 1}: {sumel}");
            }
        }
    }
}
