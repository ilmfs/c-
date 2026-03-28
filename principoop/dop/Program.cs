namespace dop
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("введите n:");
            int n = int.Parse(Console.ReadLine());
            int s = 0;
            while (n!=1)
            {
                if (n % 2 == 0)
                    n = n / 2;
                else
                    n = 3 * n + 1;
                s++;
            }
            Console.WriteLine(s);
        }
    }
}
