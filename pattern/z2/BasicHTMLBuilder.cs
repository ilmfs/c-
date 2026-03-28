namespace z2
{
    public class BasicHTMLBuilder : IHTMLBuilder
    {
        private HTMLPage _page = new HTMLPage();

        public void BuildHeader(string title)
        {
            _page.Add($"<html>");
            _page.Add($"<head><title>{title}</title></head>");
        }

        public void BuildBody(string content)
        {
            _page.Add($"<body>{content}</body>");
        }

        public void BuildFooter()
        {
            _page.Add("</html>");
        }

        public HTMLPage GetPage()
        {
            return _page;
        }
    }
}
