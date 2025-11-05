using AuthServer.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace AuthServer.Data
{
    public class AppDbContext : IdentityDbContext<ApplicationUser>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options) { }

        public DbSet<Application> Applications { get; set; }
        public DbSet<UserApplication> UserApplications { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<UserApplication>()
                .HasKey(ua => new { ua.UserId, ua.ApplicationId });

            builder.Entity<UserApplication>()
                .HasOne(ua => ua.User)
                .WithMany(u => u.UserApplications)
                .HasForeignKey(ua => ua.UserId);

            builder.Entity<UserApplication>()
                .HasOne(ua => ua.Application)
                .WithMany()
                .HasForeignKey(ua => ua.ApplicationId);
        }
    }
}
