using System;
namespace z3
{
    public class AccessDeniedException : Exception
    {
        public AccessDeniedException() : base("доступ запрещён") { }
        public AccessDeniedException(string message) : base(message) { }
        public AccessDeniedException(string message, Exception inner) : base(message, inner) { }
    }
    public class AccessControl
    {
        public void CheckAccessTime(int hour)
        {
            if (hour < 9 || hour > 18)
                throw new AccessDeniedException($"время {hour}:00 не входит в диапазон 9-18");
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            AccessControl control = new AccessControl();
            try
            {
                Console.Write("введите час (0-23): ");
                int hour = int.Parse(Console.ReadLine());
                control.CheckAccessTime(hour);
                Console.WriteLine("доступ разрешён");
            }
            catch (AccessDeniedException ex)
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
