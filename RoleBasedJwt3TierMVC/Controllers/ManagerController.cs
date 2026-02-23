using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RoleBasedJwt3TierMVC.BAL;
using RoleBasedJwt3TierMVC.Helpers;
using RoleBasedJwt3TierMVC.Models;
using static RoleBasedJwt3TierMVC.BAL.AccountBAL;

namespace RoleBasedJwt3TierMVC.Controllers
{
    public class ManagerController : Controller
    {
        private readonly UserBAL _bal = new UserBAL();

       
        [Authorize(Roles = "Manager")]
        public IActionResult Dashboard()
        {
            var leaves = _bal.GetAllLeaveRequests();
            return View(leaves);
        }

        [HttpPost]
        public IActionResult UpdateLeaveStatus(int leaveId, string status, string remark)
        {
            // breakpoint here
            _bal.UpdateLeaveStatus(leaveId, status);
            return Ok();
        }

        public IActionResult Home()
        {
            return View();
        }


        [Authorize(Roles = "Manager")]
        public IActionResult Logout()
        {
            Response.Cookies.Delete("token");
            return RedirectToAction("Login", "Account");
        }
    }
}
