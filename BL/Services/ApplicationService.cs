using AutoMapper;
using BL.Contracts;
using BL.Dtos;
using DAL.Contracts;
using Domains;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace BL.Services
{
    public class ApplicationService : BaseService<Application, ApplicationDto>, IApplicationRepository
    {
        private readonly ITableRepository<Application> _repo;
        private readonly ITableRepository<JobPost> _jobPostRepo;
        private readonly ITableRepository<JobSeekerProfile> _jobSeekerRepo;
        private readonly ITableRepository<Company> _companyRepo;
        private readonly IMapper _mapper;
        public ApplicationService(
             ITableRepository<Application> repo,
             ITableRepository<JobPost> jobPostRepo,
             ITableRepository<JobSeekerProfile> jobSeekerRepo,
             ITableRepository<Company> companyRepo,
             IMapper mapper,
             IUserService userService)
             : base(repo, mapper, userService)
        {
            _repo = repo;
            _jobPostRepo = jobPostRepo;
            _jobSeekerRepo = jobSeekerRepo;
            _companyRepo = companyRepo;
            _mapper = mapper;
        }


        /// <summary>
        /// Get all applications for a specific job post
        /// </summary>
        public List<ApplicationDto> GetApplicationsByJobPostId(Guid jobPostId)
        {
            // Get applications with eager loading of related data
            var applications = _repo.GetFilteredQueryable()
                .Where(a => a.JobPostId == jobPostId)
                .Include(a => a.JobSeeker)
                    .ThenInclude(js => js.User)
                .Include(a => a.CVFile)
                .ToList();

            var dtos = _mapper.Map<List<ApplicationDto>>(applications);

            // Enrich with job seeker details and job title
            var jobPost = _jobPostRepo.GetById(jobPostId);

            foreach (var dto in dtos)
            {
                var application = applications.FirstOrDefault(a => a.Id == dto.Id);

                // Safely get job seeker data
                if (application?.JobSeeker != null)
                {
                    dto.JobSeekerName = application.JobSeeker.User?.UserName ?? "Unknown";
                    dto.JobSeekerEmail = application.JobSeeker.User?.Email ?? "";

                    // JobSeeker Profile Info
                    dto.JobSeekerHeadline = application.JobSeeker.Headline;
                    dto.JobSeekerSummary = application.JobSeeker.Summary;
                    dto.JobSeekerCountry = application.JobSeeker.Country;
                    dto.JobSeekerCity = application.JobSeeker.City;
                    dto.JobSeekerYearsOfExperience = application.JobSeeker.YearsOfExperience;
                }
                else
                {
                    dto.JobSeekerName = "Unknown";
                    dto.JobSeekerEmail = "";
                }

                // Get job title and description
                dto.JobTitle = jobPost?.Title ?? "Job Post Deleted";
                dto.JobPostDescription = jobPost?.Description;
                dto.AppliedAt = application?.AppliedAt ?? DateTime.Now;
                dto.Status = (int)(application?.Status ?? ApplicationStatus.Pending);

                // Get CV file URL
                if (application?.CVFile != null)
                {
                    dto.CVFilePath = application.CVFile.BlobUrl;
                }
            }

            return dtos;
        }

        /// <summary>
        /// Get all applications for jobs belonging to a specific company
        /// </summary>
        public List<ApplicationDto> GetApplicationsByCompanyId(Guid companyId)
        {
            var jobPosts = _jobPostRepo.GetAll()
                .Where(jp => jp.CompanyId == companyId)
                .Select(jp => jp.Id)
                .ToList();

            var applications = _repo.GetFilteredQueryable()
               .Where(a => jobPosts.Contains(a.JobPostId))
               .Include(a => a.JobSeeker)
                   .ThenInclude(js => js.User)
               .Include(a => a.CVFile)
               .ToList();

            var dtos = _mapper.Map<List<ApplicationDto>>(applications);

            // Enrich with job post titles and CV data
            foreach (var dto in dtos)
            {
                var application = applications.FirstOrDefault(a => a.Id == dto.Id);
                var jobPost = _jobPostRepo.GetById(dto.JobPostId);

                dto.JobTitle = jobPost?.Title ?? "Job Post Deleted";
                dto.JobPostDescription = jobPost?.Description;
                dto.AppliedAt = application?.AppliedAt ?? DateTime.Now;
                dto.Status = (int)(application?.Status ?? ApplicationStatus.Pending);

                // Get job seeker data with profile info
                if (application?.JobSeeker != null)
                {
                    dto.JobSeekerName = application.JobSeeker.User?.UserName ?? "Unknown";
                    dto.JobSeekerEmail = application.JobSeeker.User?.Email ?? "";

                    // JobSeeker Profile Info
                    dto.JobSeekerHeadline = application.JobSeeker.Headline;
                    dto.JobSeekerSummary = application.JobSeeker.Summary;
                    dto.JobSeekerCountry = application.JobSeeker.Country;
                    dto.JobSeekerCity = application.JobSeeker.City;
                    dto.JobSeekerYearsOfExperience = application.JobSeeker.YearsOfExperience;
                }
                else
                {
                    dto.JobSeekerName = "Unknown";
                    dto.JobSeekerEmail = "";
                }

                // Get CV file URL
                if (application?.CVFile != null)
                {
                    dto.CVFilePath = application.CVFile.BlobUrl;
                }
            }

            return dtos;
        }

        /// <summary>
        /// Update application status
        /// Status: 0=Pending, 1=Reviewed, 2=Accepted, 3=Rejected
        /// </summary>
        public bool UpdateApplicationStatus(Guid applicationId, int status)
        {
            var application = _repo.GetById(applicationId);
            if (application == null) return false;

            application.Status = (ApplicationStatus)status;
            application.UpdatedDate = DateTime.Now;

            return _repo.Update(application);
        }

        /// <summary>
        /// Get application statistics for a job post
        /// </summary>
        public ApplicationStatisticsDto GetJobPostStatistics(Guid jobPostId)
        {
            var applications = _repo.GetAll()
                .Where(a => a.JobPostId == jobPostId)
                .ToList();

            return new ApplicationStatisticsDto
            {
                TotalApplications = applications.Count,
                PendingApplications = applications.Count(a => a.Status == ApplicationStatus.Pending),
                ReviewedApplications = applications.Count(a => a.Status == ApplicationStatus.Reviewed),
                AcceptedApplications = applications.Count(a => a.Status == ApplicationStatus.Accepted),
                RejectedApplications = applications.Count(a => a.Status == ApplicationStatus.Rejected)
            };
        }
        /// <summary>
        /// Get application by ID with full details
        /// </summary>
        public new ApplicationDto GetById(Guid id)
        {
            var application = _repo.GetFilteredQueryable()
                .Where(a => a.Id == id)
                .Include(a => a.JobSeeker)
                    .ThenInclude(js => js.User)
                .Include(a => a.CVFile)
                .FirstOrDefault();
            if (application == null) return null;

            var dto = _mapper.Map<ApplicationDto>(application);

            // Enrich with job seeker details and profile info
            if (application.JobSeeker != null)
            {
                dto.JobSeekerName = application.JobSeeker.User?.UserName ?? "Unknown";
                dto.JobSeekerEmail = application.JobSeeker.User?.Email ?? "";

                // JobSeeker Profile Info
                dto.JobSeekerHeadline = application.JobSeeker.Headline;
                dto.JobSeekerSummary = application.JobSeeker.Summary;
                dto.JobSeekerCountry = application.JobSeeker.Country;
                dto.JobSeekerCity = application.JobSeeker.City;
                dto.JobSeekerYearsOfExperience = application.JobSeeker.YearsOfExperience;
            }
            else
            {
                dto.JobSeekerName = "Unknown";
                dto.JobSeekerEmail = "";
            }

            // Enrich with job post details
            var jobPost = _jobPostRepo.GetById(application.JobPostId);
            dto.JobTitle = jobPost?.Title ?? "Job Post Deleted";
            dto.JobPostDescription = jobPost?.Description;

            // Get CV file URL
            if (application.CVFile != null)
            {
                dto.CVFilePath = application.CVFile.BlobUrl;
            }

            return dto;
        }
        public List<Guid> GetAppliedJobPostIdsByUserId(Guid userId)
        {
            // استخدم GetGuidsBy في الـ BaseService (الذي يستخدم الـ Repo)
            // شرط التصفية (Predicate): التطبيقات التي أنشأها المستخدم الحالي (ApplicantUserId) وحالتها = 1 (Active)
            // شرط التحديد (SelectPredicate): اختر فقط JobPostId
            return _repo.GetGuidsBy(a => a.ApplicantUserId == userId && a.CurrentState == 1, a => a.JobPostId);
        }
        public IEnumerable<ApplicationDto> GetApplicationsByUserId(Guid userId)
        {
            var applications = _repo.GetFilteredQueryable()
                .Where(a => a.ApplicantUserId == userId)
                .Include(a => a.JobPost)
                    .ThenInclude(jp => jp.Company) // Include Company
                .Include(a => a.CVFile)
                .OrderByDescending(a => a.AppliedAt)
                .ToList();

            var dtos = _mapper.Map<List<ApplicationDto>>(applications);

            // Enrich with additional data
            foreach (var dto in dtos)
            {
                var application = applications.FirstOrDefault(a => a.Id == dto.Id);
                var jobPost = _jobPostRepo.GetById(dto.JobPostId);

                dto.JobTitle = jobPost?.Title ?? "Job Post Deleted";
                dto.CompanyName = jobPost?.Company?.Name ?? "Unknown Company";
                dto.AppliedAt = application?.AppliedAt ?? DateTime.Now;
                dto.Status = (int)(application?.Status ?? ApplicationStatus.Pending);

                // Get CV file URL if exists
                if (application?.CVFile != null)
                {
                    dto.CVFilePath = application.CVFile.BlobUrl;
                }
            }

            return dtos;
        }

        /// <summary>
        /// Check if user has applied to a specific job
        /// </summary>
        public bool HasUserAppliedToJob(Guid userId, Guid jobPostId)
        {
            return _repo.GetFilteredQueryable()
                .Any(a => a.ApplicantUserId == userId && a.JobPostId == jobPostId);
        }

        /// <summary>
        /// Get application ID by user and job post
        /// </summary>
        public Guid? GetApplicationId(Guid userId, Guid jobPostId)
        {
            var application = _repo.GetFilteredQueryable()
                .Where(a => a.ApplicantUserId == userId && a.JobPostId == jobPostId)
                .Select(a => new { a.Id })
                .FirstOrDefault();

            return application?.Id;
        }
}
}