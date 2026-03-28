namespace z8
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("введите N:");
            int N = int.Parse(Console.ReadLine());
            double sum = 0;
            for(int i = 1;i<=N;i++)
            {
                sum += 1.0 / i;
            }
            Console.WriteLine(sum);
        }
    }
}
