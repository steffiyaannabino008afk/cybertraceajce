
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using CYBERTRACE.Data;
using CYBERTRACE.Models.Entities;
using CYBERTRACE.Models.ViewModels;
using CYBERTRACE.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CYBERTRACE.Controllers
{
    public class ReportController : Controller
    {
        private readonly ApplicationDbContext _db;
        private readonly EvidenceStorageService _evidenceStorage;
        private readonly ILogger<ReportController> _logger;

        private const long MaxFileSizeBytes = 25 * 1024 * 1024;

        private static readonly HashSet<string> AllowedExtensions =
            new(StringComparer.OrdinalIgnoreCase)
            {
                ".jpg", ".jpeg", ".png", ".webp",
                ".pdf", ".txt", ".mp4"
            };

        private static readonly HashSet<string> AllowedCategories =
            new(StringComparer.OrdinalIgnoreCase)
            {
                "phishing", "financial-fraud", "fake-website",
                "account-compromise", "harassment",
                "identity-misuse", "other"
            };

        private static readonly HashSet<string> AllowedImpacts =
            new(StringComparer.OrdinalIgnoreCase)
            {
                "financial", "privacy", "account",
                "reputation", "emotional", "none", "other"
            };

        private static readonly HashSet<string> AllowedActions =
            new(StringComparer.OrdinalIgnoreCase)
            {
                "contacted-platform", "contacted-bank",
                "changed-security", "blocked-account",
                "contacted-authority", "no-action", "other"
            };

        public ReportController(
            ApplicationDbContext db,
            EvidenceStorageService evidenceStorage,
            ILogger<ReportController> logger)
        {
            _db = db;
            _evidenceStorage = evidenceStorage;
            _logger = logger;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View(new ReportSubmissionViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequestSizeLimit(130 * 1024 * 1024)]
        public async Task<IActionResult> Submit(
            ReportSubmissionViewModel model,
            CancellationToken cancellationToken)
        {
            var evidenceFiles =
                model.EvidenceFiles ?? new List<IFormFile>();

            var evidenceDescriptions =
                model.EvidenceDescriptions ?? new List<string>();

            var selectedCategories =
                model.SelectedCategories ?? new List<string>();

            var selectedImpacts =
                model.SelectedImpacts ?? new List<string>();

            var selectedActions =
                model.SelectedActionsTaken ?? new List<string>();

            var timelineEntries =
                model.TimelineEntries ?? new List<TimelineEntryInput>();

            if (model.ReportMethod != "anonymous" &&
                model.ReportMethod != "contact")
            {
                ModelState.AddModelError(
                    nameof(model.ReportMethod),
                    "Please select a valid reporting method.");
            }

            if (model.ReportSubject != "myself" &&
                model.ReportSubject != "someone-else" &&
                model.ReportSubject != "community")
            {
                ModelState.AddModelError(
                    nameof(model.ReportSubject),
                    "Please select a valid report subject.");
            }

            if (selectedCategories.Count == 0 ||
                selectedCategories.Any(x => !AllowedCategories.Contains(x)))
            {
                ModelState.AddModelError(
                    nameof(model.SelectedCategories),
                    "Please select valid incident categories.");
            }

            if (selectedImpacts.Count == 0 ||
                selectedImpacts.Any(x => !AllowedImpacts.Contains(x)))
            {
                ModelState.AddModelError(
                    nameof(model.SelectedImpacts),
                    "Please select valid incident impacts.");
            }

            if (selectedActions.Any(x => !AllowedActions.Contains(x)))
            {
                ModelState.AddModelError(
                    nameof(model.SelectedActionsTaken),
                    "One or more selected actions are invalid.");
            }

            if (model.IncidentCurrentStatus != "ongoing" &&
                model.IncidentCurrentStatus != "stopped" &&
                model.IncidentCurrentStatus != "uncertain")
            {
                ModelState.AddModelError(
                    nameof(model.IncidentCurrentStatus),
                    "Please select a valid incident status.");
            }

            if (evidenceFiles.Count > 5)
            {
                ModelState.AddModelError(
                    nameof(model.EvidenceFiles),
                    "A maximum of 5 evidence files is allowed.");
            }

            foreach (var file in evidenceFiles)
            {
                if (file == null || file.Length <= 0)
                {
                    ModelState.AddModelError(
                        nameof(model.EvidenceFiles),
                        "An uploaded file is empty.");
                    continue;
                }

                if (file.Length > MaxFileSizeBytes)
                {
                    ModelState.AddModelError(
                        nameof(model.EvidenceFiles),
                        "Each evidence file must be 25 MB or smaller.");
                    continue;
                }

                string extension = Path.GetExtension(file.FileName);

                if (!AllowedExtensions.Contains(extension))
                {
                    ModelState.AddModelError(
                        nameof(model.EvidenceFiles),
                        "One or more file types are not allowed.");
                    continue;
                }

                if (!await HasValidFileSignatureAsync(
                    file, extension, cancellationToken))
                {
                    ModelState.AddModelError(
                        nameof(model.EvidenceFiles),
                        "A file's contents do not match its file type.");
                }
            }

            if (!ModelState.IsValid)
            {
                return View("Index", model);
            }

            var savedFileNames = new List<string>();

            try
            {
                var submittedAt = DateTime.UtcNow;

                // Generate a one-time verification code.
                var verificationCode = GenerateVerificationCode();

                // Store only its SHA-256 hash.
                var trackingCodeHash = Convert.ToHexString(
                    SHA256.HashData(
                        Encoding.UTF8.GetBytes(verificationCode)));

                var report = new CyberReport
                {
                    ReferenceNumber = GenerateReferenceNumber(),

                    TrackingCodeHash = trackingCodeHash,

                    CurrentReviewStatus = "Submitted",

                    LastUpdatedAtUtc = submittedAt,

                    ReportMethod = model.ReportMethod,

                    ContactName = model.ReportMethod == "contact"
                        ? model.ContactName : null,

                    ContactEmail = model.ReportMethod == "contact"
                        ? model.ContactEmail : null,

                    ContactPhone = model.ReportMethod == "contact"
                        ? model.ContactPhone : null,

                    ReportSubject = model.ReportSubject,
                    SubjectRelationship = model.SubjectRelationship,
                    SubjectContextNote = model.SubjectContextNote,
                    CommunityGroupName = model.CommunityGroupName,
                    CommunityAffectedCount = model.CommunityAffectedCount,

                    SelectedCategoriesJson =
                        JsonSerializer.Serialize(selectedCategories),

                    IncidentDate = model.IncidentDate,
                    DateUnknown = model.DateUnknown,
                    IncidentTime = model.IncidentTime,
                    TimeZone = model.TimeZone,
                    ApproximateDateTimeNote = model.ApproximateDateTimeNote,

                    PlatformOption = model.PlatformOption,
                    PlatformOtherName = model.PlatformOtherName,
                    PlatformUnknown = model.PlatformUnknown,
                    AccountType = model.AccountType,
                    AccountIdentifier = model.AccountIdentifier,

                    IncidentDescription = model.IncidentDescription,

                    CategoryDetailsJson = JsonSerializer.Serialize(new
                    {
                        model.PhishingChannel,
                        model.PhishingSender,
                        model.PhishingPurpose,
                        model.PhishingHasLink,
                        model.PhishingLinkOpened,
                        model.PhishingInfoShared,

                        model.FinancialMoneyLost,
                        model.FinancialAmount,
                        model.FinancialTransactionDate,
                        model.FinancialPaymentMethod,
                        model.FinancialTransactionRef,
                        model.FinancialBankContacted,

                        model.FakeSiteName,
                        model.FakeSiteUrl,
                        model.FakeSiteDiscovery,
                        model.FakeSiteSuspicionReason,

                        model.AccountAffectedService,
                        model.AccountStillAccessible,
                        model.AccountUnusualActivityNoticeTime,
                        model.AccountActivityDetails,

                        model.HarassmentPlatform,
                        model.HarassmentFrequency,
                        model.HarassmentPeriod,
                        model.HarassmentHasEvidence,

                        model.IdentityImpersonatedType,
                        model.IdentityPlatform,
                        model.IdentityMisuseImpact,

                        model.OtherIncidentDetails
                    }),

                    SelectedImpactsJson =
                        JsonSerializer.Serialize(selectedImpacts),

                    IncidentCurrentStatus = model.IncidentCurrentStatus,
                    OtherPeopleAffected = model.OtherPeopleAffected,

                    SelectedActionsTakenJson =
                        JsonSerializer.Serialize(selectedActions),

                    ActionsTakenDetails = model.ActionsTakenDetails,
                    ReportedElsewhere = model.ReportedElsewhere,
                    PreviousReportDetails = model.PreviousReportDetails,
                    AdditionalInformation = model.AdditionalInformation,

                    EvidenceReasonIfNone = model.EvidenceReasonIfNone,
                    ConfirmAccuracy = model.ConfirmAccuracy,
                    SubmittedAtUtc = submittedAt
                };

                // Add initial public review status.
                report.StatusHistory.Add(new CyberReportStatusHistory
                {
                    Status = "Submitted",
                    PublicNote = "Your report has been received successfully.",
                    ChangedAtUtc = submittedAt
                });

                // Add meaningful incident timeline entries.
                foreach (var entry in timelineEntries.Where(
                    x => !string.IsNullOrWhiteSpace(x.Description)))
                {
                    report.TimelineEntries.Add(new ReportTimelineEntry
                    {
                        EventDate = entry.EventDate,
                        ApproximateTime = entry.ApproximateTime,
                        Description = entry.Description!.Trim()
                    });
                }

                // Save evidence files privately.
                for (int i = 0; i < evidenceFiles.Count; i++)
                {
                    var file = evidenceFiles[i];

                    var stored = await _evidenceStorage.SaveAsync(
                        file, cancellationToken);

                    savedFileNames.Add(stored.StoredFileName);

                    report.EvidenceFiles.Add(new ReportEvidence
                    {
                        OriginalFileName = Path.GetFileName(file.FileName),

                        StoredFileName = stored.StoredFileName,

                        ContentType = GetSafeContentType(
                            Path.GetExtension(file.FileName)),

                        FileSizeBytes = stored.FileSizeBytes,

                        Description = i < evidenceDescriptions.Count
                            ? evidenceDescriptions[i] : null,

                        Sha256Hash = stored.Sha256Hash,

                        UploadedAtUtc = submittedAt
                    });
                }

                // Save report, evidence metadata and status history
                // together in one database transaction.
                await using var transaction =
                    await _db.Database.BeginTransactionAsync(
                        cancellationToken);

                _db.CyberReports.Add(report);

                await _db.SaveChangesAsync(cancellationToken);

                await transaction.CommitAsync(cancellationToken);

                // Temporary confirmation information.
                TempData["ReportReference"] = report.ReferenceNumber;
                TempData["VerificationCode"] = verificationCode;
                TempData["EvidenceCount"] = report.EvidenceFiles.Count;
                TempData["SubmittedAtUtc"] = submittedAt.ToString("O");

                return RedirectToAction(nameof(Confirmation));
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "An error occurred while saving a CYBERTRACE report.");

                // Clean up evidence files if saving fails.
                foreach (string fileName in savedFileNames)
                {
                    try
                    {
                        _evidenceStorage.Delete(fileName);
                    }
                    catch (Exception cleanupException)
                    {
                        _logger.LogError(
                            cleanupException,
                            "Could not clean up an evidence file.");
                    }
                }

                ModelState.AddModelError(
                    string.Empty,
                    "We could not complete your submission. Please try again.");

                return View("Index", model);
            }
        }

        [HttpGet]
        public IActionResult Confirmation()
        {
            if (TempData["ReportReference"] is not string reference)
            {
                return RedirectToAction(nameof(Index));
            }

            var model = new ReportConfirmationViewModel
            {
                ReferenceNumber = reference,

                VerificationCode =
                    TempData["VerificationCode"]?.ToString()
                    ?? string.Empty,

                EvidenceCount = int.TryParse(
                    TempData["EvidenceCount"]?.ToString(),
                    out int count) ? count : 0,

                SubmittedAtUtc = DateTime.TryParse(
                    TempData["SubmittedAtUtc"]?.ToString(),
                    out DateTime date) ? date : DateTime.UtcNow
            };

            return View(model);
        }

        private static string GenerateReferenceNumber()
        {
            byte[] randomBytes = RandomNumberGenerator.GetBytes(10);

            return "CTR-" + Convert.ToHexString(randomBytes);
        }

        private static string GenerateVerificationCode()
        {
            byte[] randomBytes = RandomNumberGenerator.GetBytes(16);

            return Convert.ToHexString(randomBytes);
        }

        private static string GetSafeContentType(string extension)
        {
            return extension.ToLowerInvariant() switch
            {
                ".jpg" or ".jpeg" => "image/jpeg",
                ".png" => "image/png",
                ".webp" => "image/webp",
                ".pdf" => "application/pdf",
                ".txt" => "text/plain",
                ".mp4" => "video/mp4",
                _ => "application/octet-stream"
            };
        }

        private static async Task<bool> HasValidFileSignatureAsync(
            IFormFile file,
            string extension,
            CancellationToken cancellationToken)
        {
            byte[] header = new byte[12];

            await using var stream = file.OpenReadStream();

            int read = await stream.ReadAsync(
                header.AsMemory(0, header.Length),
                cancellationToken);

            if (extension.Equals(".jpg", StringComparison.OrdinalIgnoreCase) ||
                extension.Equals(".jpeg", StringComparison.OrdinalIgnoreCase))
            {
                return read >= 3 &&
                    header[0] == 0xFF &&
                    header[1] == 0xD8 &&
                    header[2] == 0xFF;
            }

            if (extension.Equals(".png", StringComparison.OrdinalIgnoreCase))
            {
                byte[] signature =
                {
                    0x89, 0x50, 0x4E, 0x47,
                    0x0D, 0x0A, 0x1A, 0x0A
                };

                return read >= 8 &&
                    header.Take(8).SequenceEqual(signature);
            }

            if (extension.Equals(".webp", StringComparison.OrdinalIgnoreCase))
            {
                return read >= 12 &&
                    Encoding.ASCII.GetString(header, 0, 4) == "RIFF" &&
                    Encoding.ASCII.GetString(header, 8, 4) == "WEBP";
            }

            if (extension.Equals(".pdf", StringComparison.OrdinalIgnoreCase))
            {
                return read >= 5 &&
                    Encoding.ASCII.GetString(header, 0, 5) == "%PDF-";
            }

            if (extension.Equals(".mp4", StringComparison.OrdinalIgnoreCase))
            {
                return read >= 8 &&
                    Encoding.ASCII.GetString(header, 4, 4) == "ftyp";
            }

            if (extension.Equals(".txt", StringComparison.OrdinalIgnoreCase))
            {
                stream.Position = 0;

                using var reader = new StreamReader(
                    stream,
                    new UTF8Encoding(false, true),
                    detectEncodingFromByteOrderMarks: true,
                    bufferSize: 1024,
                    leaveOpen: true);

                char[] sample = new char[4096];

                try
                {
                    await reader.ReadAsync(
                        sample.AsMemory(),
                        cancellationToken);

                    return true;
                }
                catch (DecoderFallbackException)
                {
                    return false;
                }
            }

            return false;
        }
    }
}
