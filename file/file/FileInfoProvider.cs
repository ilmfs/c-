using System;
using System.IO;

public class FileInfoProvider
{
    public long GetFileSize(string path)
    {
        return new FileInfo(path).Length;
    }
    public DateTime GetCreationDate(string path)
    {
        return File.GetCreationTime(path);
    }
    public DateTime GetLastModifiedDate(string path)
    {
        return File.GetLastWriteTime(path);
    }
    public bool IsReadOnly(string path)
    {
        return File.GetAttributes(path).HasFlag(FileAttributes.ReadOnly);
    }
}
