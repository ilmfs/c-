namespace z2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] a = { 1, 2, 6, 7, 9, 22, 42 };
            Console.WriteLine("исходный массив");
            foreach (int x in a)
            Console.Write(x + " ");
            Console.WriteLine();

            Array.Sort(a);
            Console.WriteLine("отсортированный массив");
            foreach (int x in a)
                Console.Write(x + " ");
            Console.WriteLine();
            Console.Write("введите k:");
            int k = int.Parse(Console.ReadLine());
            int index = Array.BinarySearch(a, k);
            if (index >= 0)
                Console.WriteLine("число найдено");
            else
                Console.WriteLine("число не найдено");
            int c = 0;
            for (int i = 0; i < a.Length; i++)
            {
                if (a[i] % 2 != 0)
                    c++;
            }
            Console.WriteLine(c);
        }
    }
}
