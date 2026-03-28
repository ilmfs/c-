namespace z6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("введите номер вагона:");
            int n = int.Parse(Console.ReadLine());
            switch (n)
            {
                case >= 10 and <= 17:
                    Console.WriteLine("купейный");
                    break;

                case >= 1 and < 10:
                    Console.WriteLine("плацкартный");
                    break;

                default:
                    Console.WriteLine("такого вагона нет");
                    break;
            }
        }
    }
}
