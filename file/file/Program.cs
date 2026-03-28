using System;
using System.IO;

namespace z1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var fm = new FileManager();
            var info = new FileInfoProvider();

            string file = "lomako.vv";
            try
            {
                fm.CreateFile(file, "hi");
                Console.WriteLine(fm.ReadFile(file));
            }
            catch (Exception ex)
            {
                Console.WriteLine("ошибка при создании/чтении: " + ex.Message);
            }
            Console.WriteLine(File.Exists(file) ? "файл существует" : "файл не найден");
            if (File.Exists(file))
            {
                Console.WriteLine("размер: " + info.GetFileSize(file));
                Console.WriteLine("создан: " + info.GetCreationDate(file));
                Console.WriteLine("изменён: " + info.GetLastModifiedDate(file));
            }
            string copy = "lomako_copy.vv";
            try
            {
                fm.CopyFile(file, copy);
                Console.WriteLine("копия создана");
            }
            catch (Exception ex)
            {
                Console.WriteLine("ошибка копирования: " + ex.Message);
            }
            string moved = Path.Combine("new_folder", "lomako_copy.vv");
            try
            {
                Directory.CreateDirectory("new_folder");

                if (File.Exists(moved))
                    File.Delete(moved);

                fm.MoveFile(copy, moved);
                Console.WriteLine("файл перемещён");
            }
            catch (Exception ex)
            {
                Console.WriteLine("ошибка перемещения: " + ex.Message);
            }
            try
            {
                string newName = "lomako.vi";
                string newPath = Path.Combine(Directory.GetCurrentDirectory(), newName);

                if (File.Exists(newPath))
                    File.Delete(newPath);

                fm.RenameFile(file, newName);
                Console.WriteLine("файл переименован");
            }
            catch (Exception ex)
            {
                Console.WriteLine("ошибка переименования: " + ex.Message);
            }
            try
            {
                fm.DeleteFile("нет_такого_файла.ii");
            }
            catch (Exception ex)
            {
                Console.WriteLine("ошибка удаления: " + ex.Message);
            }
            try
            {
                if (File.Exists("ivanov.io") && File.Exists(moved))
                {
                    long s1 = info.GetFileSize("lomako.vi");
                    long s2 = info.GetFileSize(moved);

                    Console.WriteLine(s1 == s2 ? "размеры равны" : "размеры различаются");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("ошибка сравнения: " + ex.Message);
            }
            try
            {
                foreach (var f in Directory.GetFiles(".", "*.vv"))
                    File.Delete(f);

                Console.WriteLine("файлы *.vv удалены");
            }
            catch (Exception ex)
            {
                Console.WriteLine("ошибка удаления *.vv: " + ex.Message);
            }
            Console.WriteLine("файлы в директории:");
            foreach (var f in Directory.GetFiles("."))
                Console.WriteLine(f);
            try
            {
                File.SetAttributes("lomako.vi", FileAttributes.ReadOnly);
                fm.WriteFile("ivanov.io", "новый текст");
            }
            catch
            {
                Console.WriteLine("запись запрещена");
            }
            if (File.Exists("lomako.vi"))
                Console.WriteLine("read-only: " + info.IsReadOnly("lomako.vi"));
            Console.ReadLine();
        }
    }
}
