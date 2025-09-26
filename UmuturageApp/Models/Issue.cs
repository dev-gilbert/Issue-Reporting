using System.ComponentModel.DataAnnotations;

namespace UmuturageApp.Models
{
    public class Issue
    {
        public int Id { get; set; }

        [Required]
        public string Title { get; set; } = string.Empty;

        [Required]
        public string Description { get; set; } = string.Empty;

        [Required]
        public string Category { get; set; } = string.Empty;

        public string Status { get; set; } = "Gishya";

        public string? AttachmentUrl { get; set; }

        [Required]
        public string ReporterName { get; set; } = string.Empty;

        [Required, EmailAddress]
        public string ReporterEmail { get; set; } = string.Empty;

        public string? ReporterPhone { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime? StatusChangedAt { get; set; }
        public string? StatusChangedBy { get; set; }
    }
}