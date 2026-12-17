
using System.ComponentModel.DataAnnotations;

namespace CYBERTRACE.Models.Entities
{
    public class ReportTimelineEntry
    {
        public int Id { get; set; }

        public int CyberReportId { get; set; }

        public CyberReport CyberReport { get; set; } = null!;

        public DateOnly? EventDate { get; set; }

        [StringLength(40)]
        public string? ApproximateTime { get; set; }

        [Required]
        [StringLength(500)]
        public string Description { get; set; } = string.Empty;
    }
}
