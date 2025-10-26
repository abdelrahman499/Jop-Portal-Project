using BL.Dtos.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Dtos
{
    public class ApplicationDto:BaseDto
    {
        // 1. Foreign Key to the Job Post being applied to
        public Guid JobPostId { get; set; }
        public Guid JobSeekerId { get; set; }     // FK -> JobSeekerProfile
        // 2. Foreign Key to the Job Seeker's User Id (from ApplicationUser)
        public Guid ApplicantUserId { get; set; }
        [Required(ErrorMessage = "Cover Letter is required.")]
        [StringLength(100, ErrorMessage = "Cover Letter must not exceed 100 characters.")]
        public string? CoverLetter { get; set; }
        // 4. Reference to the CV File ID (assuming the CV is already uploaded)
        // If not uploaded, the application process will require uploading it first.
        public Guid? CVFileId { get; set; }
        // 5. Status of the application ( Pending = 0,Reviewed = 1,Accepted = 2,Rejected = 3)
        public int Status { get; set; } // default to 1 (Pending)
        // 6. Date of application
        public DateTime AppliedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }


        // ===== ADDED PROPERTIES FOR EMPLOYER MODULE DISPLAY =====
        // ===== JOB POST INFO =====
        public string? JobTitle { get; set; }
        public string? JobPostDescription { get; set; }

        // ===== APPLICANT USER INFO =====
        public string? JobSeekerName { get; set; }
        public string? JobSeekerEmail { get; set; }
        public string? JobSeekerPhone { get; set; }

        // ===== JOB SEEKER PROFILE INFO (NEW) =====
        public string? JobSeekerHeadline { get; set; }           // Professional headline
        public string? JobSeekerSummary { get; set; }            // Professional summary/bio
        public string? JobSeekerCountry { get; set; }
        public string? JobSeekerCity { get; set; }
        public byte? JobSeekerYearsOfExperience { get; set; }

        // ===== CV/FILE INFO =====
        public string? CVFilePath { get; set; }
        public string? CompanyName { get; set; }
    }
}
