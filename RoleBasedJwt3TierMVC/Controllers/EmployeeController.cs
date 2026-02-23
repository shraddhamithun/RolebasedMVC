using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RoleBasedJwt3TierMVC.BAL;
using System.Security.Claims;

[Authorize(Roles = "Employee")]
public class EmployeeController : Controller
{
    AccountBAL bal = new AccountBAL();
    public IActionResult Dashboard()
    {
        return View();
    }

    public IActionResult ApplyLeave()
    {
        return View();
    }
    [HttpPost]
    public IActionResult ApplyLeave(LeaveRequest model)
    {
        var email = User.Claims
            .FirstOrDefault(c => c.Type == ClaimTypes.Email)?.Value;

        var user = bal.GetUserByEmail(email);

        model.UserId = user.UserId;
        model.Status = "Pending";

        // Call BAL method (you will create this)
        bal.ApplyLeave(model);

        TempData["Success"] = "Leave request submitted successfully!";
        return RedirectToAction("LeaveHistory");
    }
    public IActionResult LeaveHistory()
    {
        var email = User.Claims
            .FirstOrDefault(c => c.Type == ClaimTypes.Email)?.Value;

        var user = bal.GetUserByEmail(email);

        var list = bal.GetLeaveHistory(user.UserId);

        return View(list);
    }

    public IActionResult Opportunities()
    {
        return View();
    }
    

}
