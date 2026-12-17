using System.ComponentModel.DataAnnotations;

namespace CYBERTRACE.Models.ViewModels
{
    public class TrackReportViewModel
    {
        [Required(ErrorMessage = "Please enter your report reference number.")]
        [Display(Name = "Report Reference Number")]
        [StringLength(40)]
        public string ReferenceNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please enter your verification code.")]
        [Display(Name = "Verification Code")]
        [StringLength(40)]
        public string VerificationCode { get; set; } = string.Empty;

        public bool HasSearched { get; set; }
        public bool IsFound { get; set; }
        public string? ErrorMessage { get; set; }

        // Minimal public-safe tracking details (never includes private contact info, evidence, or internal notes)
        public string? CurrentStatus { get; set; }
        public DateTime? SubmittedAtUtc { get; set; }
        public DateTime? LastUpdatedAtUtc { get; set; }
        public string? PublicUpdateNote { get; set; }
        public List<TrackStatusStepViewModel> StatusTimeline { get; set; } = new();
    }

    public class TrackStatusStepViewModel
    {
        public string Status { get; set; } = string.Empty;
        public DateTime ChangedAtUtc { get; set; }
        public string? PublicNote { get; set; }
    }
}
