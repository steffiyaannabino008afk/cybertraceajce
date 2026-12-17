using System.ComponentModel.DataAnnotations;

namespace CYBERTRACE.Models.Entities
{
    public static class ReportStatuses
    {
        public const string Submitted = "Submitted";
        public const string UnderInitialReview = "Under Initial Review";
        public const string UnderReview = "Under Review";
        public const string AdditionalInfoRequested = "Additional Information Requested";
        public const string ActionRecorded = "Action Recorded";
        public const string Closed = "Closed";

        public static readonly string[] All =
        {
            Submitted,
            UnderInitialReview,
            UnderReview,
            AdditionalInfoRequested,
            ActionRecorded,
            Closed
        };
    }

    public class IncidentReport
    {
        public int Id { get; set; }

        [Required, MaxLength(40)]
        public string ReferenceNumber { get; set; } = string.Empty;

        [Required, MaxLength(128)]
        public string VerificationCodeHash { get; set; } = string.Empty;

        [Required, MaxLength(20)]
        public string ReportMethod { get; set; } = "anonymous";

        [Required, MaxLength(30)]
        public string ReportSubject { get; set; } = "myself";

        [MaxLength(100)]
        public string? SubjectRelationship { get; set; }

        [MaxLength(500)]
        public string? SubjectContextNote { get; set; }

        [MaxLength(150)]
        public string? CommunityGroupName { get; set; }

        public int? CommunityAffectedCount { get; set; }

        public DateOnly? IncidentDate { get; set; }
        public bool DateUnknown { get; set; }

        [MaxLength(20)]
        public string? IncidentTime { get; set; }

        [Required, MaxLength(60)]
        public string TimeZone { get; set; } = "Asia/Kolkata";

        [MaxLength(300)]
        public string? ApproximateDateTimeNote { get; set; }

        [Required, MaxLength(120)]
        public string PlatformDisplay { get; set; } = string.Empty;

        public bool PlatformUnknown { get; set; }

        [MaxLength(100)]
        public string? AccountType { get; set; }

        [MaxLength(160)]
        public string? AccountIdentifier { get; set; }

        [Required, MaxLength(8000)]
        public string IncidentDescription { get; set; } = string.Empty;

        public string? CategoryDetailsJson { get; set; }

        [Required, MaxLength(500)]
        public string SelectedImpactsCsv { get; set; } = string.Empty;

        [Required, MaxLength(30)]
        public string IncidentCurrentStatus { get; set; } = string.Empty;

        [MaxLength(1000)]
        public string? OtherPeopleAffected { get; set; }

        [MaxLength(500)]
        public string? SelectedActionsTakenCsv { get; set; }

        [MaxLength(1500)]
        public string? ActionsTakenDetails { get; set; }

        [MaxLength(20)]
        public string? ReportedElsewhere { get; set; }

        [MaxLength(1000)]
        public string? PreviousReportDetails { get; set; }

        [MaxLength(2000)]
        public string? AdditionalInformation { get; set; }

        [MaxLength(80)]
        public string? EvidenceReasonIfNone { get; set; }

        [Required, MaxLength(50)]
        public string CurrentStatus { get; set; } = ReportStatuses.Submitted;

        [Required, MaxLength(20)]
        public string Priority { get; set; } = "Normal";

        public DateTime SubmittedAtUtc { get; set; } = DateTime.UtcNow;
        public DateTime LastUpdatedAtUtc { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public ReporterContact? ContactInfo { get; set; }
        public ICollection<ReportCategory> Categories { get; set; } = new List<ReportCategory>();
        public ICollection<TimelineEntry> TimelineEntries { get; set; } = new List<TimelineEntry>();
        public ICollection<EvidenceFile> EvidenceFiles { get; set; } = new List<EvidenceFile>();
        public ICollection<OfficerNote> OfficerNotes { get; set; } = new List<OfficerNote>();
        public ICollection<ReportStatusHistory> StatusHistory { get; set; } = new List<ReportStatusHistory>();
    }
}
