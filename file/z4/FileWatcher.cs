using System;
using System.IO;
public class FileWatcher
{
    private readonly FileSystemWatcher _watcher;
    private readonly string _csvPath = "events.csv";
    public FileWatcher(string folderPath)
    {
        _watcher = new FileSystemWatcher(folderPath);
        _watcher.NotifyFilter =
            NotifyFilters.FileName |
            NotifyFilters.LastWrite |
            NotifyFilters.Size;
        _watcher.Created += OnCreated;
        _watcher.Deleted += OnDeleted;
        _watcher.Changed += OnChanged;
        _watcher.Renamed += OnRenamed;
        _watcher.EnableRaisingEvents = true;

        if (!File.Exists(_csvPath))
            File.WriteAllText(_csvPath, "event;file;time\n");
    }
    private void Log(string eventType, string file)
    {
        string line = $"{eventType};{file};{DateTime.Now}";
        File.AppendAllText(_csvPath, line + "\n");
    }
    private void OnCreated(object sender, FileSystemEventArgs e)
    {
        Log("created", e.Name);
        Console.WriteLine($"created: {e.Name}");
    }
    private void OnDeleted(object sender, FileSystemEventArgs e)
    {
        Log("deleted", e.Name);
        Console.WriteLine($"deleted: {e.Name}");
    }
    private void OnChanged(object sender, FileSystemEventArgs e)
    {
        Log("changed", e.Name);
        Console.WriteLine($"changed: {e.Name}");
    }
    private void OnRenamed(object sender, RenamedEventArgs e)
    {
        Log("renamed", $"{e.OldName} -> {e.Name}");
        Console.WriteLine($"renamed: {e.OldName} -> {e.Name}");
    }
}
