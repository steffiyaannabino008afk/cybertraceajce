
using System.ComponentModel.DataAnnotations;

namespace CYBERTRACE.Models.Entities
{
    public class ReportEvidence
    {
        public int Id { get; set; }

        public int CyberReportId { get; set; }

        public CyberReport CyberReport { get; set; } = null!;

        [Required]
        [StringLength(255)]
        public string OriginalFileName { get; set; } = string.Empty;

        [Required]
        [StringLength(255)]
        public string StoredFileName { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string ContentType { get; set; } = string.Empty;

        public long FileSizeBytes { get; set; }

        [StringLength(1000)]
        public string? Description { get; set; }

        [Required]
        [StringLength(64)]
        public string Sha256Hash { get; set; } = string.Empty;

        public DateTime UploadedAtUtc { get; set; }
    }
}
