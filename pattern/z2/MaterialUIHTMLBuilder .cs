namespace z2
{
    public class MaterialUIHTMLBuilder : IHTMLBuilder
    {
        private HTMLPage _page = new HTMLPage();

        public void BuildHeader(string title)
        {
            _page.Add("<html>");
            _page.Add("<head>");
            _page.Add($"<title>{title}</title>");
            _page.Add("<link href=\"https://fonts.googleapis.com/icon?family=Material+Icons\" rel=\"stylesheet\">");
            _page.Add("</head>");
        }

        public void BuildBody(string content)
        {
            _page.Add($"<body><div class=\"mui-panel\">{content}</div></body>");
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
