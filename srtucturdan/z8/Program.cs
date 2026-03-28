namespace z8
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("введите первую строку: ");
            string s1 = Console.ReadLine();
            Console.Write("введите вторую строку: ");
            string s2 = Console.ReadLine();
            s1 = s1.Replace(" ", "").ToLower();
            s2 = s2.Replace(" ", "").ToLower();
            if (s1.Length != s2.Length)
            {
                Console.WriteLine("строки не являются перестановками");
                return;
            }
            char[] a1 = s1.ToCharArray();
            char[] a2 = s2.ToCharArray();
            Array.Sort(a1);
            Array.Sort(a2);
            if (new string(a1) == new string(a2))
                Console.WriteLine("строки являются перестановками");
            else
                Console.WriteLine("строки не являются перестановками");
        }
    }
}
