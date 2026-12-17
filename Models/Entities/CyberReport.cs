
using System.ComponentModel.DataAnnotations;

namespace CYBERTRACE.Models.Entities
{
    public class CyberReport
    {
        public int Id { get; set; }

        [Required]
        [StringLength(30)]
        public string ReferenceNumber { get; set; } = string.Empty;

        [StringLength(64)]
        public string? TrackingCodeHash { get; set; }

        [Required]
        [StringLength(30)]
        public string ReportMethod { get; set; } = "anonymous";

        [StringLength(120)]
        public string? ContactName { get; set; }

        [StringLength(160)]
        public string? ContactEmail { get; set; }

        [StringLength(30)]
        public string? ContactPhone { get; set; }

        [Required]
        [StringLength(30)]
        public string ReportSubject { get; set; } = "myself";

        [StringLength(100)]
        public string? SubjectRelationship { get; set; }

        [StringLength(500)]
        public string? SubjectContextNote { get; set; }

        [StringLength(150)]
        public string? CommunityGroupName { get; set; }

        public int? CommunityAffectedCount { get; set; }

        [Required]
        public string SelectedCategoriesJson { get; set; } = "[]";

        public DateOnly? IncidentDate { get; set; }

        public bool DateUnknown { get; set; }

        [StringLength(40)]
        public string? IncidentTime { get; set; }

        [StringLength(60)]
        public string TimeZone { get; set; } = "Asia/Kolkata";

        [StringLength(300)]
        public string? ApproximateDateTimeNote { get; set; }

        [StringLength(80)]
        public string? PlatformOption { get; set; }

        [StringLength(120)]
        public string? PlatformOtherName { get; set; }

        public bool PlatformUnknown { get; set; }

        [StringLength(100)]
        public string? AccountType { get; set; }

        [StringLength(160)]
        public string? AccountIdentifier { get; set; }

        [Required]
        [StringLength(8000)]
        public string IncidentDescription { get; set; } = string.Empty;

        public string? CategoryDetailsJson { get; set; }

        [Required]
        public string SelectedImpactsJson { get; set; } = "[]";

        [Required]
        [StringLength(30)]
        public string IncidentCurrentStatus { get; set; } = string.Empty;

        [StringLength(1000)]
        public string? OtherPeopleAffected { get; set; }

        public string SelectedActionsTakenJson { get; set; } = "[]";

        [StringLength(1500)]
        public string? ActionsTakenDetails { get; set; }

        [StringLength(20)]
        public string? ReportedElsewhere { get; set; }

        [StringLength(1000)]
        public string? PreviousReportDetails { get; set; }

        [StringLength(2000)]
        public string? AdditionalInformation { get; set; }

        [StringLength(80)]
        public string? EvidenceReasonIfNone { get; set; }

        public bool ConfirmAccuracy { get; set; }

        public DateTime SubmittedAtUtc { get; set; }

        // Review progress, separate from the incident's current condition.
        [Required]
        [StringLength(50)]
        public string CurrentReviewStatus { get; set; } = "Submitted";

        public DateTime? LastUpdatedAtUtc { get; set; }

        public List<ReportEvidence> EvidenceFiles { get; set; } = new();

        public List<ReportTimelineEntry> TimelineEntries { get; set; } = new();

        public List<CyberReportStatusHistory> StatusHistory { get; set; } = new();
    }
}
