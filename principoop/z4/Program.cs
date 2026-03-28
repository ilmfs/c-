namespace z4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("введие х:");
            double x = double.Parse(Console.ReadLine());
            double y;
            if (x ==2)
            {
               y = x * Math.Sin(2 * x);
            }
            else if (x<2)
            {
                y = Math.Exp(-2 * x) * Math.Cos(2 * x);
            }
            else
            {
                Console.WriteLine("функция не определена для x > 2");
                return;
            }
            Console.WriteLine(y);
        }
    }
}
