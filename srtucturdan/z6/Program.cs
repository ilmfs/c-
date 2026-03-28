namespace z6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("введите строку: ");
            string s = Console.ReadLine();
            int[] mas = new int[char.MaxValue];
            foreach (char c in s)
                mas[c]++;
            char chastsimv = s[0];
            int kolvpovt = mas[s[0]];
            foreach (char c in s)
            {
                if (mas[c] > kolvpovt)
                {
                    kolvpovt = mas[c];
                    chastsimv = c;
                }
            }
            Console.WriteLine($"самый частый символ: '{chastsimv}'");
            Console.WriteLine($"количество повторений: {kolvpovt}");
        }
    }
}
