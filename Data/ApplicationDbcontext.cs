
using CYBERTRACE.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace CYBERTRACE.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<CyberReport> CyberReports { get; set; }

        public DbSet<ReportEvidence> ReportEvidence { get; set; }

        public DbSet<ReportTimelineEntry> ReportTimelineEntries { get; set; }

        public DbSet<CyberReportStatusHistory> CyberReportStatusHistories { get; set; }
    }
}
