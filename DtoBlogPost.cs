namespace Blogging_Platform_API
{
    public class DtoBlogPost
    {
        public string title { get; set; } = "";
        public string content { get; set; } = "";
        public string category { get; set; } = "";
        public List<String> tags { get; set; } = new List<String>();
    }
}
