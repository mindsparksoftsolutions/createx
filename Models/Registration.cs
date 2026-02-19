using System.ComponentModel.DataAnnotations;

namespace CreateX2026.Models
{
    public class Registration
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Team Name is required")]
        public string TeamName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Team Leader Name is required")]
        public string LeaderName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid Email Address")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Mobile Number is required")]
        [RegularExpression(@"^[0-9]{10,12}$", ErrorMessage = "Mobile number must be 10-12 digits")]
        public string Mobile { get; set; } = string.Empty;

        [Required(ErrorMessage = "College/Organisation Name is required")]
        public string College { get; set; } = string.Empty;

        [Required(ErrorMessage = "State is required")]
        public string State { get; set; } = string.Empty;

        [Required(ErrorMessage = "District is required")]
        public string District { get; set; } = string.Empty;

        [Required(ErrorMessage = "Track is required")]
        public string Track { get; set; } = string.Empty; // Idea, Prototype

        [Required(ErrorMessage = "Theme is required")]
        public string Theme { get; set; } = string.Empty;

        [Required]
        public string Attendance { get; set; } = "No"; // Yes, No

        public string Accommodation { get; set; } = "No"; // Yes, No (Only for Girls)

        public int? AccomCount { get; set; }

        public string? FilePath { get; set; }

        public string Status { get; set; } = "Pending"; // Pending, Selected, Rejected

        public string? RegistrationNumber { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public List<TeamMember> TeamMembers { get; set; } = new List<TeamMember>();
    }
}
