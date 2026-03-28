using System;
using System.Security;
namespace z2
{
    public class FileSecurity
    {
        public void OpenSecureFile(string path)
        {
            throw new UnauthorizedAccessException($"нет доступа к файлу: {path}");
        }
    }
    public class FileAccessManager
    {
        private readonly FileSecurity security = new FileSecurity();
        public void AccessFile(string path)
        {
            try
            {
                security.OpenSecureFile(path);
            }
            catch (UnauthorizedAccessException ex)
            {
                LogException(ex);
                throw new SecurityException("ошибка безопасности при доступе к файлу", ex);
            }
        }
        private void LogException(Exception ex)
        {
            Console.WriteLine("=== лог исключения ===");
            Console.WriteLine("тип: " + ex.GetType().Name);
            Console.WriteLine("сообщение: " + ex.Message);
            Console.WriteLine("стек вызовов:");
            Console.WriteLine(ex.StackTrace);
            if (ex.InnerException != null)
            {
                Console.WriteLine("--- внутреннее исключение ---");
                Console.WriteLine("тип: " + ex.InnerException.GetType().Name);
                Console.WriteLine("сообщение: " + ex.InnerException.Message);
            }
            Console.WriteLine("=============================");
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            FileAccessManager manager = new FileAccessManager();
            try
            {
                Console.Write("введите путь к файлу: ");
                string path = Console.ReadLine();
                manager.AccessFile(path);
                Console.WriteLine("файл успешно открыт");
            }
            catch (SecurityException ex)
            {
                Console.WriteLine("ошибка безопасности: " + ex.Message);
                if (ex.InnerException != null)
                {
                    Console.WriteLine("причина: " + ex.InnerException.Message);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("непредвиденная ошибка: " + ex.Message);
            }
        }
    }
}
