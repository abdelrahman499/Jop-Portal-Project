//using AutoMapper;
//using BL.Contracts;
//using BL.Dtos;
//using DAL.Contracts;
//using Domains;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace BL.Services
//{
//    public class JobPostService : BaseService<JobPost, JobPostDto>, IJobPostRepository
//    {
//        public JobPostService(ITableRepository<JobPost> repo, IMapper mapper, IUserService userService) : base(repo, mapper, userService)
//        {
//        }
//    }
//}

using AutoMapper;
using BL.Contracts;
using BL.Dtos;
using DAL.Contracts;
using Domains;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core; // 💡 هذا هو الحل للخطأ الأول
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace BL.Services
{
    public class JobPostService : BaseService<JobPost, JobPostDto>, IJobPostRepository
    {
        private readonly ITableRepository<JobPost> _repo;
        private readonly ITableRepository<JobCategory> _categoryRepo;
        private readonly ITableRepository<JobType> _jobTypeRepo;
        private readonly ITableRepository<Company> _companyRepo;
        private readonly IMapper _mapper;
        private readonly ITableRepository<Application> _applicationRepo;

        public JobPostService(
            ITableRepository<JobPost> repo,
            ITableRepository<Application> applicationRepo,
            ITableRepository<JobCategory> categoryRepo,
            ITableRepository<JobType> jobTypeRepo,
            ITableRepository<Company> companyRepo,
            IMapper mapper,
            IUserService userService)
            : base(repo, mapper, userService)
        {
            _repo = repo;
            _categoryRepo = categoryRepo;
            _jobTypeRepo = jobTypeRepo;
            _companyRepo = companyRepo;
            _mapper = mapper;
            _applicationRepo = applicationRepo;
        }

        /// <summary>
        /// Get all job posts with category and type names
        /// </summary>
        public new List<JobPostDto> GetAll()
        {
            var jobPosts = _repo.GetAll();
            var categories = _categoryRepo.GetAll();
            var jobTypes = _jobTypeRepo.GetAll();

            var jobPostDtos = _mapper.Map<List<JobPostDto>>(jobPosts);

            foreach (var dto in jobPostDtos)
            {
                dto.JobCategoryName = categories.FirstOrDefault(c => c.Id == dto.JobCategoryId)?.Name;
                dto.JobTypeName = jobTypes.FirstOrDefault(jt => jt.Id == dto.JobTypeId)?.Name;
            }

            return jobPostDtos;
        }

        /// <summary>
        /// Get job posts by company ID
        /// </summary>
        public List<JobPostDto> GetJobPostsByCompanyId(Guid companyId)
        {
            var jobPosts = _repo.GetAll().Where(jp => jp.CompanyId == companyId).ToList();
            var categories = _categoryRepo.GetAll();
            var jobTypes = _jobTypeRepo.GetAll();

            var jobPostDtos = _mapper.Map<List<JobPostDto>>(jobPosts);

            foreach (var dto in jobPostDtos)
            {
                dto.JobCategoryName = categories.FirstOrDefault(c => c.Id == dto.JobCategoryId)?.Name;
                dto.JobTypeName = jobTypes.FirstOrDefault(jt => jt.Id == dto.JobTypeId)?.Name;
            }

            return jobPostDtos;
        }

        /// <summary>
        /// Get job post by ID with category and type names
        /// </summary>
        public new JobPostDto GetById(Guid id)
        {
            var jobPost = _repo.GetById(id);
            if (jobPost == null) return null;

            var dto = _mapper.Map<JobPostDto>(jobPost);

            var category = _categoryRepo.GetById(jobPost.JobCategoryId);
            dto.JobCategoryName = category?.Name;

            if (jobPost.JobTypeId.HasValue)
            {
                var jobType = _jobTypeRepo.GetById(jobPost.JobTypeId.Value);
                dto.JobTypeName = jobType?.Name;
            }

            return dto;
        }

        /// <summary>
        /// Toggle job post active status
        /// </summary>
        public bool ToggleActiveStatus(Guid jobPostId)
        {
            var jobPost = _repo.GetById(jobPostId);
            if (jobPost == null) return false;

            jobPost.IsActive = !jobPost.IsActive;
            jobPost.UpdatedDate = DateTime.Now;

            return _repo.Update(jobPost);
        }

        /// <summary>
        /// Check if user owns the job post through their company
        /// </summary>
        public bool IsJobPostOwnedByUser(Guid jobPostId, Guid userId)
        {
            var jobPost = _repo.GetById(jobPostId);
            if (jobPost == null) return false;

            return jobPost.CreatedByUserId == userId;
        }

        public new bool Update(JobPostDto dto)
        {
            var existingJobPost = _repo.GetById(dto.Id);
            if (existingJobPost == null) return false;

            // Update only scalar properties
            existingJobPost.Title = dto.Title;
            existingJobPost.Description = dto.Description;
            existingJobPost.Requirements = dto.Requirements;
            existingJobPost.JobCategoryId = dto.JobCategoryId;
            existingJobPost.JobTypeId = dto.JobTypeId;
            existingJobPost.Country = dto.Country;
            existingJobPost.City = dto.City;
            existingJobPost.MinExperienceYears = dto.MinExperienceYears;
            existingJobPost.MaxExperienceYears = dto.MaxExperienceYears;
            existingJobPost.MinSalary = dto.MinSalary;
            existingJobPost.MaxSalary = dto.MaxSalary;
            existingJobPost.Currency = dto.Currency;
            existingJobPost.IsActive = dto.IsActive;
            existingJobPost.UpdatedDate = DateTime.Now;
            existingJobPost.Status = dto.Status;

            return _repo.Update(existingJobPost);
        }

        public Dtos.PagedResult<JobPostDto> SortingAndPaginate(string sortBy, string sortOrder, int pageNumber, int pageSize)
        {
            // 1. التصفية الأساسية (جلب جميع الوظائف النشطة فقط)
            var query = _repo.GetFilteredQueryable(j => j.CurrentState == 1);
            query = query.Include(j => j.Company);

            // 2. 💡 تطبيق الفرز (SORTING)

            if (sortOrder.Equals("desc", StringComparison.OrdinalIgnoreCase))
            {
                query = sortBy.ToLower() switch
                {
                    "salary" => query.OrderByDescending(j => j.MinSalary),
                    "title" => query.OrderByDescending(j => j.Title),
                    "date" or _ => query.OrderByDescending(j => j.CreatedDate), // الافتراضي هو التاريخ تنازلي
                };
            }
            else // asc (تصاعدي)
            {
                query = sortBy.ToLower() switch
                {
                    "salary" => query.OrderBy(j => j.MinSalary),
                    "title" => query.OrderBy(j => j.Title),
                    "date" or _ => query.OrderBy(j => j.CreatedDate), // الافتراضي هو التاريخ تصاعدي
                };
            }

            // 3. 💡 تطبيق التقسيم (PAGINATION)
            var totalItems = query.Count();

            var items = query.Skip((pageNumber - 1) * pageSize)
                             .Take(pageSize)
                             .ToList();

            // 4. تعيين النتيجة وإرجاعها
            var mappedItems = _mapper.Map<List<JobPostDto>>(items);

            return new Dtos.PagedResult<JobPostDto>
            {
                Items = mappedItems,
                TotalItems = totalItems,
                PageNumber = pageNumber,
                PageSize = pageSize
            };
        }

        public JobPostDto? GetJobWithCompany(Guid id)
        {
            var job = _repo.GetOneBy(j => j.Id == id, new[] { "Company" });
            return job == null ? null : _mapper.Map<JobPostDto>(job);
        }

        public List<JobPostDto> GetAllWithIncludes()
        {
            // نجيب الوظائف مع علاقاتها
            var jobs = _repo.GetFilteredQueryable()
                .Include(j => j.Company)
                .Include(j => j.JobCategory)
                .Include(j => j.JobType)
                .ToList();

            return _mapper.Map<List<JobPostDto>>(jobs);
        }
        public List<JobPostDto> GetRecentlyPostedJobs(int count = 6)
        {
            var jobs = _repo.GetFilteredQueryable()
                .Where(j => j.IsActive && j.CurrentState == 1) // Active jobs only
                .Include(j => j.Company)
                .OrderByDescending(j => j.CreatedDate)
                .Take(count)
                .ToList();

            return _mapper.Map<List<JobPostDto>>(jobs);
        }

        // 🟢 Trending Jobs (الأكثر تقديمات)
        public List<JobPostDto> GetTrendingJobs(int count = 6)
        {
            // Get application counts per job
            var jobApplicationCounts = _applicationRepo.GetFilteredQueryable()
                .Where(a => a.CurrentState == 1) // Active applications
                .GroupBy(a => a.JobPostId)
                .Select(g => new { JobPostId = g.Key, ApplicationCount = g.Count() })
                .ToList();

            // Get active jobs
            var activeJobs = _repo.GetFilteredQueryable()
                .Where(j => j.IsActive && j.CurrentState == 1)
                .Include(j => j.Company)
                .ToList();

            // Join and order by application count
            var trendingJobs = activeJobs
                .GroupJoin(jobApplicationCounts,
                    job => job.Id,
                    count => count.JobPostId,
                    (job, counts) => new { Job = job, ApplicationCount = counts.FirstOrDefault()?.ApplicationCount ?? 0 })
                .OrderByDescending(x => x.ApplicationCount)
                .ThenByDescending(x => x.Job.CreatedDate)
                .Take(count)
                .Select(x => x.Job)
                .ToList();

            return _mapper.Map<List<JobPostDto>>(trendingJobs);
        }

        // 🟢 Get jobs with application statistics
        public List<JobPostWithStatsDto> GetJobsWithApplicationStats()
        {
            var jobs = _repo.GetFilteredQueryable()
                .Where(j => j.IsActive && j.CurrentState == 1)
                .Include(j => j.Company)
                .ToList();

            var jobIds = jobs.Select(j => j.Id).ToList();

            var applicationCounts = _applicationRepo.GetFilteredQueryable()
                .Where(a => jobIds.Contains(a.JobPostId) && a.CurrentState == 1)
                .GroupBy(a => a.JobPostId)
                .Select(g => new { JobPostId = g.Key, ApplicationCount = g.Count() })
                .ToList();

            var result = jobs.Select(job =>
            {
                var applicationCount = applicationCounts
                    .FirstOrDefault(ac => ac.JobPostId == job.Id)?.ApplicationCount ?? 0;

                return new JobPostWithStatsDto
                {
                    Id = job.Id,
                    Title = job.Title,
                    CompanyName = job.Company?.Name,
                    City = job.City,
                    Country = job.Country,
                    MinSalary = job.MinSalary,
                    MaxSalary = job.MaxSalary,
                    Currency = job.Currency,
                    PublishedAt = job.CreatedDate.GetValueOrDefault(),
                    ApplicationCount = applicationCount,
                    IsActive = job.IsActive
                };
            }).ToList();

            return result;
        }

    }
}