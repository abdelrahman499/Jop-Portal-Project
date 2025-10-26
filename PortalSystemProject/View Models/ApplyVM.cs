using BL.Dtos;
using System;
using System.ComponentModel.DataAnnotations;

namespace PortalSystemProject.View_Models
{
    public class ApplyViewModel
    {
        public Guid JobPostId { get; set; }
        public string JobTitle { get; set; } = string.Empty;

        // Data to be collected from the user
        [Required(ErrorMessage = "Cover Letter is required.")]
        public string? CoverLetter { get; set; }

        // List of existing CVs for the job seeker to choose from
        // Assuming there is a CVFileDto
        public List<CVFileDto> ExistingCVs { get; set; } = new List<CVFileDto>();

        [Required(ErrorMessage = "Please select or upload a CV.")]
        public Guid? SelectedCVFileId { get; set; }
    }
}
