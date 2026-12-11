
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using WorkSphere.Web.Models;

namespace WorkSphere.Web.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public HomeController(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
            {
                return Challenge();
            }

            var roles = await _userManager.GetRolesAsync(user);

            ViewBag.DisplayName = string.IsNullOrWhiteSpace(user.FullName)
                ? user.Email
                : user.FullName;

            ViewBag.Email = user.Email;
            ViewBag.Role = roles.FirstOrDefault() ?? "Role not assigned";

            ViewBag.IsAdmin = roles.Contains("Admin");
            ViewBag.IsHR = roles.Contains("HR");
            ViewBag.IsViewer = roles.Contains("Viewer");

            return View();
        }
    }
}
