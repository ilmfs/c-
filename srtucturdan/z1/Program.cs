namespace z1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int [] x =  { 1, 3, 5, 15, 25, 66, 23 };
            int sum = 0;
            int kolvo = 0;
            for (int i = 0; i < x.Length; i++) 
            {
                if (x[i] % 5 == 0) 
                {
                    sum += x[i];
                    kolvo++;
                }
            }
            if (kolvo>0)
            {
                double avg = (double)sum / kolvo;
                Console.WriteLine(avg);
            }
            else
            {
                Console.WriteLine("нет чисел, кратных 5");
            }

        }
    }
}
