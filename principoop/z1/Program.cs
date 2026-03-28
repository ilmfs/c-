namespace z1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double monitor = 300;
            double systemblock = 500;
            double klava = 100;
            double mouse = 50;
            double pc = (monitor + systemblock + klava + mouse);
            double threepc = pc * 3;
            Console.Write("введите N:");
            int N = int.Parse(Console.ReadLine());
            double n = pc * N;
            Console.WriteLine("3 компьютера:" + threepc);
            Console.WriteLine("N компьютеров:" + n);
        }
    }
}
