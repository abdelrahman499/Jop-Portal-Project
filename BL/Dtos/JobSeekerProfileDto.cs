using BL.Dtos.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace BL.Dtos
{
    public class JobSeekerProfileDto:BaseDto
    {
        public Guid UserId { get; set; }          // FK -> ApplicationUser
        public string? Headline { get; set; }
        public string? Summary { get; set; }
        public string? Country { get; set; }
        public string? City { get; set; }
        public byte? YearsOfExperience { get; set; }
        public DateTime CreatedAt { get; set; }

        public string? Email { get; set; }
        [RegularExpression(@"^\+?\d*$", ErrorMessage = "Phone number can only contain digits")]
        public string? Phone { get; set; }
        public string? UserName { get; set; }

        public ApplicationUserDto? User { get; set; }


        // For password change
        public string? NewPassword { get; set; }
        public string? ConfirmPassword { get; set; }


        public CVFileDto? CV { get; set; }
        public string? CVFileName { get; set; }
        public string? CVUrl { get; set; }



    }
}
