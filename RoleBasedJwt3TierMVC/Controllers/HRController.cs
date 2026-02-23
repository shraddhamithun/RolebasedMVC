using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RoleBasedJwt3TierMVC.BAL;
using Google.Apis.Auth.OAuth2;
using Google.Apis.Services;
using Google.Apis.Sheets.v4;
using Google.Apis.Sheets.v4.Data;


namespace RoleBasedJwt3TierMVC.Controllers
{
    [Authorize(Roles = "HR")]
    public class HRController : Controller
    {
        private readonly ApplicationBAL _applicationBAL;
        private readonly string spreadsheetId = "1yRFpBRReHbtRxg0QkVGjaEIvxQJD0gwRRw3EaEZe33w";
        private readonly EmailService _emailService;


        public HRController(ApplicationBAL applicationBAL, EmailService emailService)
        {
            _applicationBAL = applicationBAL;
            _emailService = emailService;

        }

        // 1️⃣ HR Dashboard
        [HttpGet]
        public IActionResult HRDashboard()
        {
            var model = _applicationBAL.GetPositionWiseCount();
            return View(model);
        }

        // 2️⃣ Applications list (with / without skill filter)
        [HttpGet]
        //public IActionResult ApplicationsReceived(string skill)
        //{
        //    var data = _applicationBAL.GetApplications(skill);
        //    ViewBag.Skill = skill;
        //    return View(data);
        //}

        // 3️⃣ Update application status (AJAX)
        [HttpPost]
        public IActionResult UpdateStatus(int applicationId, string status)
        {
            _applicationBAL.UpdateStatus(applicationId, status);

            if (status == "Selected")
            {
                var application = _applicationBAL.GetApplicationById(applicationId);

                if (application != null)
                {
                    _emailService.SendOfferLetter(application.Email, application.FullName);
                }
            }

            return Json(true);
        }

        [HttpGet]
        public IActionResult ReviewApplication(int id, string returnUrl = null)
        {
            var application = _applicationBAL
                                .GetApplications(null)
                                .FirstOrDefault(x => x.ApplicationId == id);

            if (application == null)
                return NotFound();

            ViewBag.ReturnUrl = returnUrl;  // previous page URL save
            return View(application);
        }
        [HttpPost]
        public IActionResult ApproveCandidate(int applicationId, string remark, string returnUrl)
        {
            _applicationBAL.ApproveApplication(applicationId, remark);

            if (!string.IsNullOrEmpty(returnUrl))
                return Redirect(returnUrl);  // go back to previous page

            return RedirectToAction("ApplicationsReceived");  // fallback
        }
        [HttpPost]
        public IActionResult RejectCandidate(int applicationId, string remark, string returnUrl)
        {
            _applicationBAL.RejectApplication(applicationId, remark);

            if (!string.IsNullOrEmpty(returnUrl))
                return Redirect(returnUrl);

            return RedirectToAction("ApplicationsReceived");
        }
        [HttpGet]
        public IActionResult ConductExamForm(int id, string returnUrl)
        {
            var candidate = _applicationBAL.GetApplications(null)
                             .FirstOrDefault(x => x.ApplicationId == id);

            if (candidate == null)
                return NotFound();

            ViewBag.ReturnUrl = returnUrl;

            // Default Google Form link
            ViewBag.GoogleFormLink = "https://docs.google.com/forms/d/e/1FAIpQLSebluUP6f-LWoDLXNqWE5C0crAAlsOYYO-5ESQd-_aXALr9Vw/viewform?usp=sharing&ouid=115904418808804195881";

            return View(candidate); // View = ConductExamForm.cshtml
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SendExamLink(int applicationId, string examLink, string returnUrl)
        {
            try
            {
                var candidate = _applicationBAL.GetApplications(null)
                                 .FirstOrDefault(x => x.ApplicationId == applicationId);

                if (candidate == null)
                    return NotFound();

                // Send email
                EmailService emailService = new EmailService();
                emailService.SendExamLink(candidate.Email, candidate.FullName, "Skill Assessment Exam", examLink);

                // Update status in DB
                _applicationBAL.UpdateStatus(applicationId, "Exam Link Sent");

                TempData["Message"] = $"Exam link sent to {candidate.FullName} successfully.";

                return Redirect(returnUrl ?? Url.Action("ApplicationsReceived", "HR"));
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error sending exam: {ex.Message}";
                return Redirect(returnUrl ?? Url.Action("ApplicationsReceived", "HR"));
            }
        }
        public async Task<IActionResult> GetExamResults()
        {
            string[] Scopes = { SheetsService.Scope.SpreadsheetsReadonly };
            string ApplicationName = "HR Exam Portal";

            GoogleCredential credential;

            var path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "googlekey.json");

            using (var stream = new FileStream(path, FileMode.Open, FileAccess.Read))
            {
                credential = GoogleCredential.FromStream(stream).CreateScoped(Scopes);
            }

            var service = new SheetsService(new BaseClientService.Initializer()
            {
                HttpClientInitializer = credential,
                ApplicationName = ApplicationName,
            });

            var spreadsheetId = "1yRFpBRReHbtRxg0QkVGjaEIvxQJD0gwRRw3EaEZe33w";  //  Sheet ID
            var range = "Form Responses 1!A2:G";

            var request = service.Spreadsheets.Values.Get(spreadsheetId, range);
            ValueRange response = await request.ExecuteAsync();
            IList<IList<object>> values = response.Values;

            return View(values);
        }

        // ================= Applications List =================
        [HttpGet]
        public async Task<IActionResult> ApplicationsReceived(string skill)
        {
            var data = _applicationBAL.GetApplications(skill);
            var scores = await GetExamScoresAsync();

            foreach (var app in data)
            {
                app.Score = "Not Attempted";

                if (scores.TryGetValue(app.Email, out string scoreValue)
                    && !string.IsNullOrEmpty(scoreValue))
                {
                    app.Score = scoreValue;

                    var parts = scoreValue.Split('/');

                    if (double.TryParse(parts[0].Trim(), out double examScore))
                    {
                        // ✅ PASS CONDITION
                        if (examScore >= 3)
                        {
                            if (app.Status != "Selected")
                            {
                                app.Status = "Selected";

                                // Update Application Status
                                _applicationBAL.UpdateStatus(app.ApplicationId, "Selected");

                                //  Create Employee
                                _applicationBAL.CreateEmployeeFromApplication(app);
                            }
                        }
                        //  FAIL CONDITION
                        else
                        {
                            if (app.Status != "Rejected")
                            {
                                app.Status = "Rejected";
                                _applicationBAL.UpdateStatus(app.ApplicationId, "Rejected");
                            }
                        }
                    }
                }
            }

            ViewBag.Skill = skill;
            return View(data);
        }

        // ================= Google Sheet Service =================
        private SheetsService GetGoogleSheetService()
        {
            var path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "googlekey.json");

            GoogleCredential credential;

            using (var stream = new FileStream(path, FileMode.Open, FileAccess.Read))
            {
                credential = GoogleCredential.FromStream(stream)
                    .CreateScoped(SheetsService.Scope.SpreadsheetsReadonly);
            }

            return new SheetsService(new BaseClientService.Initializer()
            {
                HttpClientInitializer = credential,
                ApplicationName = "HR Exam System"
            });
        }

        // ================= Fetch Exam Scores =================
        private async Task<Dictionary<string, string>> GetExamScoresAsync()
        {
            var scores = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

            var service = GetGoogleSheetService();
            var range = "Form Responses 1!A2:L"; // A to L (0–11 columns)

            var request = service.Spreadsheets.Values.Get(spreadsheetId, range);
            var response = await request.ExecuteAsync();
            var rows = response.Values;

            if (rows == null)
                return scores;

            int scoreCol = 1;     // स्कोर column
            int emailCol1 = 7;    // What is your MailID?
            int emailCol2 = 11;   // ईमेल पता

            foreach (var row in rows)
            {
                string email = null;

                if (emailCol1 < row.Count && !string.IsNullOrWhiteSpace(row[emailCol1]?.ToString()))
                    email = row[emailCol1].ToString().Trim();
                else if (emailCol2 < row.Count && !string.IsNullOrWhiteSpace(row[emailCol2]?.ToString()))
                    email = row[emailCol2].ToString().Trim();

                string score = scoreCol < row.Count ? row[scoreCol]?.ToString()?.Trim() : null;

                if (!string.IsNullOrEmpty(email))
                {
                    if (!scores.ContainsKey(email))
                    {
                        scores[email] = score ?? "Not Attempted";
                    }
                    else
                    {
                        // Overwrite with latest score
                        scores[email] = score ?? scores[email];
                    }
                }

            }

            return scores;
        }

        // ================= View Score Detail =================
        public async Task<IActionResult> ViewScoreDetail(string email)
        {
            if (string.IsNullOrEmpty(email))
                return NotFound();

            var scores = await GetExamScoresAsync();

            if (scores.TryGetValue(email, out var score))
            {
                ViewBag.Email = email;
                ViewBag.Score = score;
                return View();
            }

            return NotFound();
        }

    }

}
    

