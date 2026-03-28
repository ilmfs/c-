public class FileEvent
{
    public string EventType { get; set; }
    public string FileName { get; set; }
    public DateTime Time { get; set; }
    public FileEvent(string type, string file)
    {
        EventType = type;
        FileName = file;
        Time = DateTime.Now;
    }
}
