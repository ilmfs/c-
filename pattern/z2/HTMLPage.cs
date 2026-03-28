namespace z2
{
    public class HTMLPage
    {
        private List<string> _parts = new List<string>();
        public void Add(string part)
        {
            _parts.Add(part);
        }
        public string GetResult()
        {
            return string.Join("\n", _parts);
        }
    }
}
