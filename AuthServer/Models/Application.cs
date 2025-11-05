namespace AuthServer.Models
{
    public class Application
    {
        public int Id { get; set; }
        public string AppKey { get; set; } = string.Empty;  // e.g., "HRApp"
        public string Name { get; set; } = string.Empty;
    }
}
