using System;
namespace z1
{
    public class OverweightLuggageException : Exception
    {
        public OverweightLuggageException()
            : base("вес багажа превышает допустимый лимит в 23 кг.") { }
        public OverweightLuggageException(string message)
            : base(message) { }
        public OverweightLuggageException(string message, Exception inner)
            : base(message, inner) { }
    }
    public class Luggage
    {
        public void CheckWeight(int weight)
        {
            if (weight > 23)
            {
                throw new OverweightLuggageException(
                    $"ваш багаж весит {weight} кг — это больше допустимых 23 кг."
                );
            }
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Luggage luggage = new Luggage();
            try
            {
                Console.Write("введите вес багажа: ");
                int weight = int.Parse(Console.ReadLine());
                luggage.CheckWeight(weight);
                Console.WriteLine("вес багажа в норме");
            }
            catch (OverweightLuggageException ex)
            {
                Console.WriteLine("ошибка: " + ex.Message);
            }
            catch (Exception ex)
            {
                Console.WriteLine("непредвиденная ошибка: " + ex.Message);
            }
        }
    }
}
