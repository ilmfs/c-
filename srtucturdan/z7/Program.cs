namespace z7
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
            char[] a1 = s1.ToCharArray();
            char[] a2 = s2.ToCharArray();
            Array.Sort(a1);
            Array.Sort(a2);
            bool anagram = new string(a1) == new string(a2);
            if (anagram)
                Console.WriteLine("строки являются анаграммами");
            else
                Console.WriteLine("строки не являются анаграммами");
        }
    }
}
