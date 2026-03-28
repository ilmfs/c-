using System;

namespace z4
{
    public static class StringExtensions
    {
        public static string ReplaceVowels(this string text)
        {
            string vowels = "aeiouAEIOUаеёиоуыэюяАЕЁИОУЫЭЮЯ";
            string result = "";
            foreach (char c in text)
            {
                if (vowels.Contains(c))
                    result += "*";
                else
                    result += c;
            }

            return result;
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            string s = "Hello world";
            string result = s.ReplaceVowels();
            Console.WriteLine("начальная строка: " + s);
            Console.WriteLine("результат: " + result);
        }
    }
}
