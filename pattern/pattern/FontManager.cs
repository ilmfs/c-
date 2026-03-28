namespace z1
{
    public class FontManager
    {
        private static FontManager _instance;
        private Dictionary<string, string> _fonts;
        private FontManager()
        {
            _fonts = new Dictionary<string, string>();
        }
        public static FontManager Instance
        {
            get
            {
                if (_instance == null)
                    _instance = new FontManager();
                return _instance;
            }
        }
        public void LoadFont(string fontName)
        {
            if (!_fonts.ContainsKey(fontName))
            {
                _fonts[fontName] = $"FontData({fontName})";
                Console.WriteLine($"font '{fontName}' loaded");
            }
            else
            {
                Console.WriteLine($"font '{fontName}' already loaded");
            }
        }
        public string GetFont(string fontName)
        {
            if (_fonts.TryGetValue(fontName, out var font))
                return font;
            Console.WriteLine($"font '{fontName}' not found");
            return null;
        }
    }
}
