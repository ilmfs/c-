namespace z2
{
    public class HTMLDirector
    {
        public HTMLPage BuildSimplePage(IHTMLBuilder builder, string title, string content)
        {
            builder.BuildHeader(title);
            builder.BuildBody(content);
            builder.BuildFooter();
            return builder.GetPage();
        }
    }
}
