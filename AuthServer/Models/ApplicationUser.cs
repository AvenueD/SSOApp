using Microsoft.AspNetCore.Identity;

namespace AuthServer.Models
{
    public class ApplicationUser : IdentityUser
    {
        public ICollection<UserApplication> UserApplications { get; set; } = new List<UserApplication>();
    }
}
