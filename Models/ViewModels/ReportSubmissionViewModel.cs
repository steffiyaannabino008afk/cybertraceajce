using System.ComponentModel.DataAnnotations;

namespace CYBERTRACE.Models.ViewModels
{
    public class ReportSubmissionViewModel : IValidatableObject
    {
        // Step 1: Reporting Method
        [Required(ErrorMessage = "Please select a reporting method.")]
        public string ReportMethod { get; set; } = "anonymous"; // "anonymous" | "contact"

        [StringLength(120)]
        public string? ContactName { get; set; }

        [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
        [StringLength(160)]
        public string? ContactEmail { get; set; }

        [StringLength(30)]
        public string? ContactPhone { get; set; }

        // Step 2: Reporting Subject
        [Required(ErrorMessage = "Please select who this report is about.")]
        public string ReportSubject { get; set; } = "myself"; // "myself" | "someone-else" | "community"

        [StringLength(100)]
        public string? SubjectRelationship { get; set; }

        [StringLength(500)]
        public string? SubjectContextNote { get; set; }

        [StringLength(150)]
        public string? CommunityGroupName { get; set; }

        [Range(1, 1000000, ErrorMessage = "Estimated affected count must be at least 1.")]
        public int? CommunityAffectedCount { get; set; }

        // Step 3: Categories
        public List<string> SelectedCategories { get; set; } = new();

        // Step 4A: Date and Time
        public DateOnly? IncidentDate { get; set; }
        public bool DateUnknown { get; set; }
        public string? IncidentTime { get; set; }
        [StringLength(60)]
        public string TimeZone { get; set; } = "Asia/Kolkata";
        [StringLength(300)]
        public string? ApproximateDateTimeNote { get; set; }

        // Step 4B: Platform / Service
        [StringLength(80)]
        public string? PlatformOption { get; set; }
        [StringLength(120)]
        public string? PlatformOtherName { get; set; }
        public bool PlatformUnknown { get; set; }
        [StringLength(100)]
        public string? AccountType { get; set; }
        [StringLength(160)]
        public string? AccountIdentifier { get; set; }

        // Step 4C: Description
        [Required(ErrorMessage = "Please describe what happened.")]
        [StringLength(8000, MinimumLength = 10, ErrorMessage = "Please provide at least 10 characters describing what happened.")]
        public string IncidentDescription { get; set; } = string.Empty;

        // Step 4D: Timeline Entries
        public List<TimelineEntryInput> TimelineEntries { get; set; } = new();

        // Step 4E: Category-Specific Questions
        // Phishing
        [StringLength(80)] public string? PhishingChannel { get; set; }
        [StringLength(160)] public string? PhishingSender { get; set; }
        [StringLength(1000)] public string? PhishingPurpose { get; set; }
        [StringLength(20)] public string? PhishingHasLink { get; set; }
        [StringLength(20)] public string? PhishingLinkOpened { get; set; }
        [StringLength(20)] public string? PhishingInfoShared { get; set; }

        // Financial Fraud
        [StringLength(20)] public string? FinancialMoneyLost { get; set; }
        [Range(0, 1000000000, ErrorMessage = "Approximate amount cannot be negative.")]
        public decimal? FinancialAmount { get; set; }
        public DateOnly? FinancialTransactionDate { get; set; }
        [StringLength(80)] public string? FinancialPaymentMethod { get; set; }
        [StringLength(120)] public string? FinancialTransactionRef { get; set; }
        [StringLength(30)] public string? FinancialBankContacted { get; set; }

        // Fake Website
        [StringLength(160)] public string? FakeSiteName { get; set; }
        [StringLength(300)] public string? FakeSiteUrl { get; set; }
        [StringLength(200)] public string? FakeSiteDiscovery { get; set; }
        [StringLength(500)] public string? FakeSiteSuspicionReason { get; set; }

        // Account Compromise
        [StringLength(160)] public string? AccountAffectedService { get; set; }
        [StringLength(20)] public string? AccountStillAccessible { get; set; }
        [StringLength(200)] public string? AccountUnusualActivityNoticeTime { get; set; }
        [StringLength(1000)] public string? AccountActivityDetails { get; set; }

        // Harassment
        [StringLength(120)] public string? HarassmentPlatform { get; set; }
        [StringLength(60)] public string? HarassmentFrequency { get; set; }
        [StringLength(200)] public string? HarassmentPeriod { get; set; }
        [StringLength(20)] public string? HarassmentHasEvidence { get; set; }

        // Identity Misuse
        [StringLength(80)] public string? IdentityImpersonatedType { get; set; }
        [StringLength(120)] public string? IdentityPlatform { get; set; }
        [StringLength(500)] public string? IdentityMisuseImpact { get; set; }

        // Other
        [StringLength(1500)] public string? OtherIncidentDetails { get; set; }

        // Step 4F: Impact & Status
        public List<string> SelectedImpacts { get; set; } = new();

        [Required(ErrorMessage = "Please select the current status of the incident.")]
        public string IncidentCurrentStatus { get; set; } = string.Empty; // "ongoing" | "stopped" | "uncertain"

        [StringLength(1000)]
        public string? OtherPeopleAffected { get; set; }

        // Step 4G: Actions Already Taken
        public List<string> SelectedActionsTaken { get; set; } = new();
        [StringLength(1500)]
        public string? ActionsTakenDetails { get; set; }
        [StringLength(20)]
        public string? ReportedElsewhere { get; set; }
        [StringLength(1000)]
        public string? PreviousReportDetails { get; set; }

        // Step 4H: Additional Information
        [StringLength(2000)]
        public string? AdditionalInformation { get; set; }

        // Step 5: Evidence
        public List<IFormFile> EvidenceFiles { get; set; } = new();
        public List<string> EvidenceDescriptions { get; set; } = new();
        [StringLength(80)]
        public string? EvidenceReasonIfNone { get; set; }

        // Step 6: Confirmation
        public bool ConfirmAccuracy { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (SelectedCategories == null || SelectedCategories.Count == 0)
            {
                yield return new ValidationResult(
                    "Please select at least one incident category.",
                    new[] { nameof(SelectedCategories) });
            }

            if (!DateUnknown && !IncidentDate.HasValue)
            {
                yield return new ValidationResult(
                    "Please enter the incident date or select that the date is unknown.",
                    new[] { nameof(IncidentDate) });
            }

            if (IncidentDate.HasValue && IncidentDate.Value > DateOnly.FromDateTime(DateTime.UtcNow.AddDays(1)))
            {
                yield return new ValidationResult(
                    "Incident date cannot be in the future.",
                    new[] { nameof(IncidentDate) });
            }

            if (!PlatformUnknown && string.IsNullOrWhiteSpace(PlatformOption))
            {
                yield return new ValidationResult(
                    "Please select the platform or service involved, or mark it as unknown.",
                    new[] { nameof(PlatformOption) });
            }

            if (!PlatformUnknown && string.Equals(PlatformOption, "Other", StringComparison.OrdinalIgnoreCase)
                && string.IsNullOrWhiteSpace(PlatformOtherName))
            {
                yield return new ValidationResult(
                    "Please specify the other platform or service name.",
                    new[] { nameof(PlatformOtherName) });
            }

            if (SelectedImpacts == null || SelectedImpacts.Count == 0)
            {
                yield return new ValidationResult(
                    "Please select at least one incident impact.",
                    new[] { nameof(SelectedImpacts) });
            }

            if (EvidenceFiles != null && EvidenceFiles.Count > 5)
            {
                yield return new ValidationResult(
                    "You can upload a maximum of 5 evidence files.",
                    new[] { nameof(EvidenceFiles) });
            }

            if ((EvidenceFiles == null || EvidenceFiles.Count == 0) && string.IsNullOrWhiteSpace(EvidenceReasonIfNone))
            {
                yield return new ValidationResult(
                    "Please attach at least one evidence file or select a reason for not providing evidence.",
                    new[] { nameof(EvidenceReasonIfNone) });
            }

            if (!ConfirmAccuracy)
            {
                yield return new ValidationResult(
                    "Please confirm that the information provided is accurate and contains no passwords, OTPs, PINs, or CVVs.",
                    new[] { nameof(ConfirmAccuracy) });
            }
        }
    }

    public class TimelineEntryInput
    {
        public DateOnly? EventDate { get; set; }
        [StringLength(40)]
        public string? ApproximateTime { get; set; }
        [StringLength(500)]
        public string? Description { get; set; }
    }

    public class ReportConfirmationViewModel
    {
        public string ReferenceNumber { get; set; } = string.Empty;
        public string VerificationCode { get; set; } = string.Empty;
        public DateTime SubmittedAtUtc { get; set; }
        public int EvidenceCount { get; set; }
    }
}
