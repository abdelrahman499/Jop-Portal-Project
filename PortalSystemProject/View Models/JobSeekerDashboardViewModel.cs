using BL.Dtos;
namespace PortalSystemProject.View_Models
{
    public class JobSeekerDashboardViewModel
    {
        public List<JobPostDto> RecentlyPostedJobs { get; set; } = new List<JobPostDto>();
        public List<JobPostDto> TrendingJobs { get; set; } = new List<JobPostDto>();
        public List<JobPostDto> AllJobs { get; set; } = new List<JobPostDto>();

    }
}
