
using System.ComponentModel.DataAnnotations;

namespace CYBERTRACE.Models.Entities
{
    public class CyberReportStatusHistory
    {
        public int Id { get; set; }

        public int CyberReportId { get; set; }

        public CyberReport? CyberReport { get; set; }

        [Required]
        [StringLength(80)]
        public string Status { get; set; } = "Submitted";

        [StringLength(500)]
        public string? PublicNote { get; set; }

        public DateTime ChangedAtUtc { get; set; } = DateTime.UtcNow;
    }
}
