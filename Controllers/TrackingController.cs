
using CYBERTRACE.Data;
using CYBERTRACE.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Text;

namespace CYBERTRACE.Controllers
{
    public class TrackingController : Controller
    {
        private readonly ApplicationDbContext _db;

        public TrackingController(ApplicationDbContext db)
        {
            _db = db;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View(new TrackReportViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(TrackReportViewModel model)
        {
            model.HasSearched = true;

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            string referenceNumber = model.ReferenceNumber.Trim();
            string verificationCode = model.VerificationCode.Trim();

            var report = await _db.CyberReports
                .Include(r => r.StatusHistory)
                .FirstOrDefaultAsync(r =>
                    r.ReferenceNumber == referenceNumber);

            if (report == null || string.IsNullOrWhiteSpace(report.TrackingCodeHash))
            {
                return ReportNotFound(model);
            }

            byte[] submittedHash = SHA256.HashData(
                Encoding.UTF8.GetBytes(verificationCode));

            byte[] storedHash;

            try
            {
                storedHash = Convert.FromHexString(report.TrackingCodeHash);
            }
            catch (FormatException)
            {
                return ReportNotFound(model);
            }

            if (storedHash.Length != submittedHash.Length ||
                !CryptographicOperations.FixedTimeEquals(
                    submittedHash, storedHash))
            {
                return ReportNotFound(model);
            }

            model.IsFound = true;
            model.ErrorMessage = null;

            model.CurrentStatus = report.CurrentReviewStatus;
            model.SubmittedAtUtc = report.SubmittedAtUtc;
            model.LastUpdatedAtUtc = report.LastUpdatedAtUtc;

            model.StatusTimeline = report.StatusHistory
                .OrderByDescending(s => s.ChangedAtUtc)
                .Select(s => new TrackStatusStepViewModel
                {
                    Status = s.Status,
                    ChangedAtUtc = s.ChangedAtUtc,
                    PublicNote = s.PublicNote
                })
                .ToList();

            return View(model);
        }

        private IActionResult ReportNotFound(TrackReportViewModel model)
        {
            model.IsFound = false;
            model.ErrorMessage =
                "No matching report was found for those details. Please check your reference number and verification code.";

            return View("Index", model);
        }
    }
}
