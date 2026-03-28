namespace z5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int chisl = 123;
            int first = chisl / 100;
            int second = (chisl / 10) % 10;
            if (first > second)
            {
                Console.WriteLine("первая цифра больше второй");
            }
            else if(second > first)
            {
                Console.WriteLine("вторая цифра больше первой");
            }
            else
            {
                Console.WriteLine("первая и вторая цифры равны");
            }
        }
    }
}
