using System;

namespace z3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Permute("abc", "");
        }
        static void Permute(string remaining, string prefix)
        {
            if (remaining.Length == 0)
            {
                Console.WriteLine(prefix);
                return;
            }
            for (int i = 0; i < remaining.Length; i++)
            {
                char current = remaining[i];
                string newRemaining = remaining.Remove(i, 1);
                Permute(newRemaining, prefix + current);
            }
        }
    }
}
