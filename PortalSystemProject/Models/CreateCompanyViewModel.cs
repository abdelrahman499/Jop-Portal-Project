using System.ComponentModel.DataAnnotations;

namespace PortalSystemProject.Models
{
    public class CreateCompanyViewModel
    {
        public Guid EmployerUserId { get; set; }

        [Required, MaxLength(200)]
        public string Name { get; set; }

        [MaxLength(100)]
        public string? Country { get; set; }

        [MaxLength(100)]
        public string? City { get; set; }

        [MaxLength(200)]
        public string? Website { get; set; }

        public string? LogoUrl { get; set; }

        public string? Description { get; set; }
    }
}
