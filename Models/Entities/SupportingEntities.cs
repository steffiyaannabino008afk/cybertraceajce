using System.ComponentModel.DataAnnotations;

namespace CYBERTRACE.Models.Entities
{
    public class ReporterContact
    {
        public int Id { get; set; }
        public int IncidentReportId { get; set; }
        public IncidentReport IncidentReport { get; set; } = null!;

        [MaxLength(120)]
        public string? Name { get; set; }

        [MaxLength(160)]
        public string? Email { get; set; }

        [MaxLength(30)]
        public string? Phone { get; set; }
    }

    public class ReportCategory
    {
        public int Id { get; set; }
        public int IncidentReportId { get; set; }
        public IncidentReport IncidentReport { get; set; } = null!;

        [Required, MaxLength(60)]
        public string CategoryKey { get; set; } = string.Empty;

        [Required, MaxLength(120)]
        public string DisplayName { get; set; } = string.Empty;
    }

    public class TimelineEntry
    {
        public int Id { get; set; }
        public int IncidentReportId { get; set; }
        public IncidentReport IncidentReport { get; set; } = null!;

        public DateOnly? EventDate { get; set; }

        [MaxLength(40)]
        public string? ApproximateTime { get; set; }

        [Required, MaxLength(500)]
        public string Description { get; set; } = string.Empty;

        public int SortOrder { get; set; }
    }

    public class EvidenceFile
    {
        public int Id { get; set; }
        public int IncidentReportId { get; set; }
        public IncidentReport IncidentReport { get; set; } = null!;

        [Required, MaxLength(260)]
        public string OriginalFileName { get; set; } = string.Empty;

        [Required, MaxLength(120)]
        public string StoredFileName { get; set; } = string.Empty;

        [Required, MaxLength(120)]
        public string ContentType { get; set; } = string.Empty;

        [Required, MaxLength(16)]
        public string FileExtension { get; set; } = string.Empty;

        public long FileSizeBytes { get; set; }

        [Required, MaxLength(64)]
        public string Sha256Hash { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? Description { get; set; }

        public DateTime UploadedAtUtc { get; set; } = DateTime.UtcNow;
    }

    public class OfficerAccount
    {
        public int Id { get; set; }

        [Required, MaxLength(60)]
        public string Username { get; set; } = string.Empty;

        [Required, MaxLength(120)]
        public string DisplayName { get; set; } = string.Empty;

        [Required, MaxLength(160)]
        public string Email { get; set; } = string.Empty;

        [Required, MaxLength(512)]
        public string PasswordHash { get; set; } = string.Empty;

        [Required, MaxLength(40)]
        public string Role { get; set; } = "Officer";

        public bool IsActive { get; set; } = true;
        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    }

    public class OfficerNote
    {
        public int Id { get; set; }
        public int IncidentReportId { get; set; }
        public IncidentReport IncidentReport { get; set; } = null!;

        [Required, MaxLength(60)]
        public string AuthorUsername { get; set; } = string.Empty;

        [Required, MaxLength(120)]
        public string AuthorDisplayName { get; set; } = string.Empty;

        [Required, MaxLength(40)]
        public string NoteType { get; set; } = "Internal Note"; // "Internal Note" | "Action Recorded"

        [Required, MaxLength(2500)]
        public string Content { get; set; } = string.Empty;

        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    }

    public class ReportStatusHistory
    {
        public int Id { get; set; }
        public int IncidentReportId { get; set; }
        public IncidentReport IncidentReport { get; set; } = null!;

        [Required, MaxLength(50)]
        public string Status { get; set; } = string.Empty;

        [MaxLength(600)]
        public string? PublicNote { get; set; }

        [MaxLength(60)]
        public string ChangedBy { get; set; } = "System";

        public DateTime ChangedAtUtc { get; set; } = DateTime.UtcNow;
    }

    public class AuditLog
    {
        public int Id { get; set; }
        public DateTime TimestampUtc { get; set; } = DateTime.UtcNow;

        [Required, MaxLength(60)]
        public string Actor { get; set; } = "System";

        [Required, MaxLength(80)]
        public string Action { get; set; } = string.Empty;

        [MaxLength(60)]
        public string? TargetReference { get; set; }

        [MaxLength(500)]
        public string? Details { get; set; }
    }
}
