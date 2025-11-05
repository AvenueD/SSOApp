namespace AuthServer.Models
{
    public class UserApplication
    {
        public string UserId { get; set; }
        public ApplicationUser User { get; set; }

        public int ApplicationId { get; set; }
        public Application Application { get; set; }

        public string Role { get; set; } = string.Empty;  // Role per app
    }
}
