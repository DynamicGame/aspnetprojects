namespace MyWebSite.Models
{
    public class MailInfo
    {
        public string Email { get; set; }
        public string Message { get; set; }
        public string Subject { get; set; }

        public List<string> Messages { get; set; } = new List<string>();

    }
}
