namespace z4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] a = { 5, 12, 8, 20, 3, 15 };
            double avg = 0;
            for (int i = 0; i < a.Length; i++)
                avg += a[i];
            avg /= a.Length;
            double el = Math.Abs(a[0] - avg);
            int index = 0;

            for (int i = 1; i < a.Length; i++)
            {
                double d = Math.Abs(a[i] - avg);
                if (d < el)
                {
                    el = d;
                    index = i;
                }
            }
            Console.WriteLine($"среднее значение: {avg}");
            Console.WriteLine($"ближайший элемент: {a[index]} (индекс {index})");
            int sum = 0;
            for (int i = 0; i < a.Length; i++)
                sum += a[i];
            Console.WriteLine($"сумма элементов: {sum}");
            if (sum >= 1000 && sum <= 9999)
                Console.WriteLine("четырёхзначное число");
            else
                Console.WriteLine("не четырёхзначное число");
        }
    }
}
