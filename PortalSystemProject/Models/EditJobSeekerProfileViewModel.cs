using BL.Dtos;
using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace PortalSystemProject.Models
{
    public class EditJobSeekerProfileViewModel
    {
        public JobSeekerProfileDto Profile { get; set; } = new JobSeekerProfileDto();
        [RegularExpression(@"^\+?\d{7,15}$", ErrorMessage = "Phone number must contain only digits and optional leading +.")]
        public string Phone
        {
            get => Profile.Phone;
            set => Profile.Phone = value;
        }

        public IFormFile? NewCVFile { get; set; } 
        public string? NewPassword { get; set; }
        public string? ConfirmPassword { get; set; }
        public CVFileDto? ExistingCV { get; set; }

    }
}
