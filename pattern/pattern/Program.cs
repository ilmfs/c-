namespace z1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            FontManager.Instance.LoadFont("Arial");
            FontManager.Instance.LoadFont("Times New Roman");
            var arial = FontManager.Instance.GetFont("Arial");
            Console.WriteLine(arial);
            var unknown = FontManager.Instance.GetFont("Comic Sans");
        }
    }
}
