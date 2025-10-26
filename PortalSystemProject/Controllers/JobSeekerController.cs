using BL.Contracts;
using BL.Dtos;
using BL.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PortalSystemProject.View_Models;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;
using System;
using System.Linq;
using System.IO;
using DAL.Migrations;


namespace PortalSystemProject.Controllers
{
    public class JobSeekerController : Controller
    {
        private readonly IJobPostRepository _jobPostService;
        private readonly IJobCategoryRepository _jobCategoryService;
        private readonly ISavedJobRepository _savedJobService;
        private readonly IApplicationRepository _applicationService;
        private readonly IUserService _userService;
        private readonly IJobSeekerProfileRepository _jobSeekerProfileService;

        private readonly IEmployerProfileRepository _employerProfileService;
        private readonly ICompanyRepository _companyService;

        public JobSeekerController(
            IJobPostRepository jobPostService,
            IJobCategoryRepository jobCategoryService,
            ISavedJobRepository savedJobService,
            IApplicationRepository applicationService,
            IUserService userService,
            IJobSeekerProfileRepository jobSeekerProfileService,
            IEmployerProfileRepository employerProfileService,
            ICompanyRepository companyService)
        {
            _jobPostService = jobPostService;
            _jobCategoryService = jobCategoryService;
            _savedJobService = savedJobService;
            _applicationService = applicationService;
            _userService = userService;
            _jobSeekerProfileService = jobSeekerProfileService;
            _employerProfileService = employerProfileService;
            _companyService = companyService;
        }
        // GET: /JobSeeker/Index
        public IActionResult Index(string? keyword, Guid? categoryId, string? location)
        {
            var viewModel = new JobSeekerDashboardViewModel();

            var jobs = _jobPostService.GetAll()
                .Where(j => j.IsActive && (int)j.Status!=3 && (int)j.Status!=0)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(keyword))
                jobs = jobs.Where(j => j.Title.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                                       j.Description.Contains(keyword, StringComparison.OrdinalIgnoreCase));

            if (categoryId.HasValue)
                jobs = jobs.Where(j => j.JobCategoryId == categoryId.Value);

            if (!string.IsNullOrWhiteSpace(location))
                jobs = jobs.Where(j => j.City.Contains(location, StringComparison.OrdinalIgnoreCase) ||
                                       j.Country.Contains(location, StringComparison.OrdinalIgnoreCase));

            Guid? userId = null;
            try { userId = _userService.GetLoggedInUser(); } catch { }
            if (userId.HasValue)
            {
                var jobSeeker = _jobSeekerProfileService.GetAll().FirstOrDefault(js => js.UserId == userId);
                if (jobSeeker != null)
                {
                    ViewBag.SavedJobIds = _savedJobService.GetAll()
                        .Where(s => s.JobSeekerId == jobSeeker.Id)
                        .Select(s => s.JobPostId)
                        .ToList();

                    ViewBag.AppliedJobIds = _applicationService.GetAll()
                            .Where(a => a.JobSeekerId == jobSeeker.Id)
                            .Select(a => a.JobPostId)
                            .ToList();
                }
                else
                {
                    ViewBag.SavedJobIds = new List<Guid>();
                    ViewBag.AppliedJobIds = new List<Guid>();

                }
            }
            else
            {
                ViewBag.SavedJobIds = new List<Guid>();
                ViewBag.AppliedJobIds = new List<Guid>();
            }
            ViewBag.Categories = _jobCategoryService.GetAll();
            ViewBag.Keyword = keyword;
            ViewBag.Location = location;
            ViewBag.SelectedCategory = categoryId;

            viewModel.AllJobs = jobs.ToList();

            if (string.IsNullOrWhiteSpace(keyword) && !categoryId.HasValue && string.IsNullOrWhiteSpace(location))
            {
                viewModel.RecentlyPostedJobs = _jobPostService.GetRecentlyPostedJobs(6);
                viewModel.TrendingJobs = _jobPostService.GetTrendingJobs(6);
            }
            else
            {
                // إذا كان في search، نظهر فقط نتائج البحث
                viewModel.RecentlyPostedJobs = new List<JobPostDto>();
                viewModel.TrendingJobs = new List<JobPostDto>();
            }

            return View(viewModel);
            //return View(jobs.ToList());
        }


        public IActionResult Details(Guid id)
        {
            var job = _jobPostService.GetById(id);
            if (job == null) return NotFound();

            Guid? userId = null;
            try { userId = _userService.GetLoggedInUser(); } catch { }

            if (userId.HasValue)
            {
                var jobSeeker = _jobSeekerProfileService.GetAll().FirstOrDefault(js => js.UserId == userId);
                if (jobSeeker != null)
                {
                    ViewBag.IsSaved = _savedJobService.GetAll()
                        .Any(s => s.JobSeekerId == jobSeeker.Id && s.JobPostId == id);

                    var hasApplied = _applicationService.HasUserAppliedToJob(userId.Value, id);
                    ViewBag.HasApplied = hasApplied;

                    // 🟢 إضافة: جلب الـ ApplicationId لعرض زر "View Application Status"
                    if (hasApplied)
                    {
                        var applicationId = _applicationService.GetApplicationId(userId.Value, id);
                        ViewBag.ApplicationId = applicationId;
                    }
                }
            }

            // 🧩 NEW PART: Get company name
            string? companyName = null;
            if (job.CreatedByUserId != Guid.Empty)
            {
                var employer = _employerProfileService.GetAll().FirstOrDefault(e => e.UserId == job.CreatedByUserId);
                if (employer?.CompanyId != null)
                {
                    var company = _companyService.GetById(employer.CompanyId.Value);
                    companyName = company?.Name;
                }
            }

            ViewBag.CompanyName = companyName ?? "Unknown Company";

            return View(job);
        }



        // POST: /JobSeeker/SaveJob
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SaveJob(Guid jobId)
        {
            Guid userId;
            try
            {
                userId = _userService.GetLoggedInUser();
            }
            catch
            {
                return Json(new { success = false, message = "User not logged in." });
            }

            var jobSeekerProfile = _jobSeekerProfileService.GetAll()
                .FirstOrDefault(p => p.UserId == userId);

            if (jobSeekerProfile == null)
            {
                return Json(new { success = false, message = "No job seeker profile found for this user." });
            }

            var alreadySaved = _savedJobService.GetAll()
                .Any(s => s.JobPostId == jobId && s.JobSeekerId == jobSeekerProfile.Id);

            if (alreadySaved)
                return Json(new { success = false, message = "You already saved this job." });

            var dto = new SavedJobDto
            {
                JobPostId = jobId,
                JobSeekerId = jobSeekerProfile.Id,
                SavedAt = DateTime.UtcNow
            };

            var success = _savedJobService.Add(dto);

            if (!success)
                return Json(new { success = false, message = "Failed to save job." });

            return Json(new { success = true, message = "Job saved successfully!" });
        }


        // GET: /JobSeeker/SavedJobs
        public IActionResult SavedJobs()
        {
            Guid userId;
            try
            {
                userId = _userService.GetLoggedInUser();
            }
            catch
            {
                return RedirectToAction("Login", "Account");
            }

            var jobSeekerProfile = _jobSeekerProfileService.GetAll()
                .FirstOrDefault(p => p.UserId == userId);

            if (jobSeekerProfile == null)
            {
                ViewBag.Message = "You don't have a job seeker profile yet.";
                return View(new List<BL.Dtos.JobPostDto>());
            }

            var jobSeekerProfileId = jobSeekerProfile.Id;

            var savedJobDtos = _savedJobService.GetAll()
                .Where(s => s.JobSeekerId == jobSeekerProfileId)
                .ToList();

            if (!savedJobDtos.Any())
            {
                return View(new List<BL.Dtos.JobPostDto>());
            }

            var savedJobPostIds = savedJobDtos.Select(s => s.JobPostId).ToList();

            var jobPosts = _jobPostService.GetAll()
                .Where(j => savedJobPostIds.Contains(j.Id))
                .ToList();

            return View(jobPosts);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult UnsaveJob(Guid jobId)
        {
            Guid userId;
            try
            {
                userId = _userService.GetLoggedInUser();
            }
            catch
            {
                return Json(new { success = false, message = "User not logged in." });
            }

            var jobSeekerProfile = _jobSeekerProfileService.GetAll()
                .FirstOrDefault(js => js.UserId == userId);

            if (jobSeekerProfile == null)
                return Json(new { success = false, message = "Job seeker profile not found." });

            var success = _savedJobService.DeleteByJobAndSeeker(jobSeekerProfile.Id, jobId);

            if (!success)
                return Json(new { success = false, message = "Job was not found or failed to remove." });

            return Json(new { success = true, message = "Job removed from saved list." });
        }
       
    }
}
