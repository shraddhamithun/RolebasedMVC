using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using RoleBasedJwt3TierMVC.Models;
using RoleBasedJwt3TierMVC.Helpers;


namespace RoleBasedJwt3TierMVC.Controllers
{
    public class HomeController : Controller
    {
        [RoleAuthorize("User")]
        public IActionResult UserDashboard()
        {
            return View();
        }

        [RoleAuthorize("Manager")]
        public IActionResult ManagerDashboard()
        {
            return View();
        }

        [RoleAuthorize("HR")]
        public IActionResult HrDashboard()
        {
            return View();
        }
        
    }
}