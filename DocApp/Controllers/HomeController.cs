using DocApp.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using System.Security.Claims;
using System.Text.Json;

namespace DocApp.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            var username = User.Identity?.Name;
            var role = User.FindFirst(ClaimTypes.Role)?.Value;

            // Extract app-specific roles
            var appsClaim = User.FindFirst("apps")?.Value;
            var apps = string.IsNullOrEmpty(appsClaim)
                ? new List<dynamic>()
                : JsonSerializer.Deserialize<List<dynamic>>(appsClaim);

            var currentApp = apps?.FirstOrDefault(a => a.GetProperty("AppKey").GetString() == "DocApp");
            var appRole = currentApp?.GetProperty("Role").GetString();

            ViewBag.User = username;
            ViewBag.AppRole = appRole;

            return View();
        }

        [Authorize(Roles = "Admin")]
        public IActionResult AdminOnlyPage() => View();
    }
}
