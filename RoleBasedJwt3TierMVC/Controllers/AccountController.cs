using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RoleBasedJwt3TierMVC.BAL;
using RoleBasedJwt3TierMVC.DAL;
using RoleBasedJwt3TierMVC.Helpers;
using RoleBasedJwt3TierMVC.Models;
using System.Security.Claims;

namespace RoleBasedJwt3TierMVC.Controllers
{
    public class AccountController : Controller
    {
        AccountBAL bal = new AccountBAL();

        public IActionResult Register()
        {

            ViewBag.Roles = bal.GetRoles();
            return View();

        }

        [HttpPost]
        public JsonResult Register([FromBody] RegisterVM model)
        {
            if (model == null)
                return Json(new { success = false, message = "Model is null" });

            int res = bal.Register(model);
            return res == 1
                ? Json(new { success = true })
                : Json(new { success = false, message = "Email already exists" });
        }

        public IActionResult Login()
        {
            ViewBag.Roles = bal.GetRoles();
            return View();
        }

        [HttpPost]
        public JsonResult Login([FromBody] LoginVM model)
        {
            var user = bal.Login(model);

            if (user == null)
                return Json(new { success = false, message = "Invalid login" });

            string token = JwtHelper.GenerateToken(user.Email, user.RoleName);

            Response.Cookies.Append("token", token, new CookieOptions
            {
                HttpOnly = true,
                SameSite = SameSiteMode.Lax,
                Secure = false
            });

            string redirectUrl = "";

            if (user.RoleName == "HR")
            {
                redirectUrl = Url.Action("HRDashboard", "HR");
            }
            else if (user.RoleName == "Employee")
            {
                redirectUrl = Url.Action("Dashboard", "Employee");
            }
            else if (user.RoleName == "Manager")
{
    redirectUrl = Url.Action("Home", "Manager");
}
else
{
    redirectUrl = Url.Action("UserDashboard", "Account");
}
            return Json(new
            {
                success = true,
                redirectUrl = redirectUrl
            });
        }


        [Authorize]
        public IActionResult UserDashboard()
        {
            SkillDAL skillDAL = new SkillDAL();
            var skills = skillDAL.GetSkills();
            return View(skills);
        }

        [Authorize]
        public IActionResult ApplyResume(string skillName)
        {
            if (string.IsNullOrEmpty(skillName))
                return RedirectToAction("UserDashboard");

            var email = User.Claims
                .FirstOrDefault(c => c.Type == ClaimTypes.Email)?.Value;

            if (email == null)
                return RedirectToAction("Login");

            var user = bal.GetUserByEmail(email);

            var application = bal.GetUserApplication(user.UserId, skillName);

            ViewBag.SkillName = skillName;
            ViewBag.Application = application;

            return View();
        }


        [Authorize]
        [HttpPost]
        public JsonResult Apply(IFormFile ResumeFile, string SkillName)
        {
            if (ResumeFile == null || string.IsNullOrEmpty(SkillName))
                return Json(new { success = false, message = "Select skill and resume" });

            var email = User.Claims
                .FirstOrDefault(c => c.Type == ClaimTypes.Email)?.Value;

            if (email == null)
                return Json(new { success = false, message = "User not logged in" });

            var user = bal.GetUserByEmail(email);
            if (user == null)
                return Json(new { success = false, message = "User not found" });

            var fileName = $"{Guid.NewGuid()}_{ResumeFile.FileName}";
            var path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/resumes", fileName);

            using (var stream = new FileStream(path, FileMode.Create))
            {
                ResumeFile.CopyTo(stream);
            }

            int res = bal.ApplyForSkill(
                user.UserId,
                SkillName,
                "/resumes/" + fileName
            );

            return res == 1
                ? Json(new { success = true, message = "Applied successfully" })
                : Json(new { success = false, message = "Failed to apply" });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Logout()
        {
            HttpContext.SignOutAsync(); // cookie-based authentication असेल तर
            return RedirectToAction("Login", "Account");
        }

    }
}
