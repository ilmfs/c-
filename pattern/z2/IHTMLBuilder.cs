namespace z2
{
    public interface IHTMLBuilder
    {
        void BuildHeader(string title);
        void BuildBody(string content);
        void BuildFooter();
        HTMLPage GetPage();
    }
}
