namespace z7
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int n = 100;
            while (n <= 999) 
            {
                int sot = n / 100;
                int des = (n / 10) % 10;
                int ed = n % 10;
                if (sot == des || sot == ed || des == ed)
                    Console.WriteLine(n);
                n++;
            }
        }
    }
}
