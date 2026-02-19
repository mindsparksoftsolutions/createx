using System.ComponentModel.DataAnnotations;

namespace CreateX2026.Models
{
    public class TeamMember
    {
        public int Id { get; set; }

        public int RegistrationId { get; set; }
        public Registration? Registration { get; set; }

        [Required(ErrorMessage = "Member Name is required")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Gender is required")]
        public string Gender { get; set; } = string.Empty;

        [Required(ErrorMessage = "Mobile Number is required")]
        [RegularExpression(@"^[0-9]{10,12}$", ErrorMessage = "Mobile number must be 10-12 digits")]
        public string Mobile { get; set; } = string.Empty;
    }
}
