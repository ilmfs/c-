using System;
using System.IO;

public class FileManager
{
    public void CreateFile(string path, string content)
    {
        File.WriteAllText(path, content);
    }
    public string ReadFile(string path)
    {
        return File.ReadAllText(path);
    }
    public void WriteFile(string path, string content)
    {
        File.WriteAllText(path, content);
    }
    public void DeleteFile(string path)
    {
        if (!File.Exists(path))
            throw new FileNotFoundException("файл не найден", path);

        File.Delete(path);
    }
    public void CopyFile(string source, string destination)
    {
        File.Copy(source, destination, overwrite: true);
    }
    public void MoveFile(string source, string destination)
    {
        File.Move(source, destination);
    }
    public void RenameFile(string path, string newName)
    {
        string dir = Path.GetDirectoryName(path);
        string newPath = Path.Combine(dir, newName);

        if (File.Exists(newPath))
            File.Delete(newPath);
        File.Move(path, newPath);
    }

}
