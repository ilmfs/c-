using System;
using System.Collections.Generic;
namespace z3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var reader = new CategoryFileReader();
            var processor = new CategoryProcessor();
            List<CategoryItem> items = reader.ReadItems();

            var counts = processor.CountByCategory(items);
            Console.WriteLine("количество записей по категориям:");

            foreach (var pair in counts)
            {
                Console.WriteLine($"{pair.Key}: {pair.Value}");
            }
            Console.ReadLine();
        }
    }
}
