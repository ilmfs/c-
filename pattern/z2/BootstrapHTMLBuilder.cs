namespace z2
{
    public class BootstrapHTMLBuilder : IHTMLBuilder
    {
        private HTMLPage _page = new HTMLPage();

        public void BuildHeader(string title)
        {
            _page.Add("<html>");
            _page.Add("<head>");
            _page.Add($"<title>{title}</title>");
            _page.Add("<link rel=\"stylesheet\" href=\"https://cdn.jsdelivr.net/npm/bootstrap@5.3.0/dist/css/bootstrap.min.css\">");
            _page.Add("</head>");
        }

        public void BuildBody(string content)
        {
            _page.Add($"<body class=\"container mt-4\"><div class=\"alert alert-primary\">{content}</div></body>");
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
