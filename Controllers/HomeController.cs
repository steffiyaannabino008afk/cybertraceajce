
using System.Diagnostics;
using System.Net;
using CYBERTRACE.Data;
using CYBERTRACE.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CYBERTRACE.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _environment;

        public HomeController(
            ApplicationDbContext context,
            IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        public IActionResult About()
        {
            return View();
        }

        // Temporary database verification.
        // Available only during local development.
        public async Task<IActionResult> DatabaseCheck()
        {
            var remoteIp = HttpContext.Connection.RemoteIpAddress;

            if (!_environment.IsDevelopment() ||
                remoteIp == null ||
                !IPAddress.IsLoopback(remoteIp))
            {
                return NotFound();
            }

            var reportCount = await _context.CyberReports
                .AsNoTracking()
                .CountAsync();

            var evidenceCount = await _context.ReportEvidence
                .AsNoTracking()
                .CountAsync();

            var timelineCount = await _context.ReportTimelineEntries
                .AsNoTracking()
                .CountAsync();

            var reports = await _context.CyberReports
                .AsNoTracking()
                .OrderByDescending(r => r.SubmittedAtUtc)
                .Select(r => new
                {
                    r.ReferenceNumber,
                    r.SubmittedAtUtc
                })
                .ToListAsync();

            var result = "CYBERTRACE DATABASE VERIFICATION\n\n";

            result += $"Total reports: {reportCount}\n";
            result += $"Evidence records: {evidenceCount}\n";
            result += $"Timeline entries: {timelineCount}\n\n";

            result += "SAVED REPORTS:\n";

            foreach (var report in reports)
            {
                result +=
                    $"{report.ReferenceNumber} | " +
                    $"{report.SubmittedAtUtc:dd MMM yyyy HH:mm} UTC\n";
            }

            return Content(result, "text/plain");
        }

        [ResponseCache(
            Duration = 0,
            Location = ResponseCacheLocation.None,
            NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel
            {
                RequestId = Activity.Current?.Id ??
                            HttpContext.TraceIdentifier
            });
        }
    }
}
