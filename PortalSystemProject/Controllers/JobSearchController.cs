using BL.Contracts;
using BL.Dtos;
using Microsoft.AspNetCore.Mvc;
using PortalSystemProject.View_Models;
using System;
using System.Linq;
using System.Collections.Generic;

namespace PortalSystemProject.Controllers
{
    public class JobSearchController : Controller
    {
        private readonly IJobPostRepository _jobPostService;
        private readonly IJobCategoryRepository _jobCategoryService;
        private readonly IApplicationRepository _applicationService;
        private readonly ISavedJobRepository _savedJobService;
        private readonly IUserService _userService;
        private readonly IJobSeekerProfileRepository _jobSeekerProfileService;
        private readonly IEmployerProfileRepository _employerProfileService;
        private readonly ICompanyRepository _companyService;

        public JobSearchController(
            IJobPostRepository jobPostService,
            IJobCategoryRepository jobCategoryService,
            IApplicationRepository applicationService,
            ISavedJobRepository savedJobService,
            IUserService userService,
            IEmployerProfileRepository employerProfileService,
            ICompanyRepository companyService,
            IJobSeekerProfileRepository jobSeekerProfileService)
        {
            _jobPostService = jobPostService;
            _jobCategoryService = jobCategoryService;
            _applicationService = applicationService;
            _savedJobService = savedJobService;
            _userService = userService;
            _jobSeekerProfileService = jobSeekerProfileService;
            _employerProfileService = employerProfileService;
            _companyService = companyService;
        }

        // GET: /JobSearch/Index
        [HttpGet]
        public IActionResult Index(JobSearchVM model)
        {
            var pagedResult = _jobPostService.SortingAndPaginate(
                model.SortBy,
                model.SortOrder,
                model.PageNumber,
                model.PageSize
            );

            // 2. تحديث النموذج بالنتائج والفئات
            model.PagedJobs = pagedResult;
            model.Categories = _jobCategoryService.GetAll();

            // 3. جلب حالة Saved/Applied للمستخدم (بقي كما هو لضمان وظائف الـ UI)
            Guid? userId = null;
            try { userId = _userService.GetLoggedInUser(); } catch { }

            ViewBag.AppliedJobIds = new List<Guid>();
            ViewBag.SavedJobIds = new List<Guid>();
            if (userId.HasValue)
            {
                ViewBag.AppliedJobIds = _applicationService.GetAppliedJobPostIdsByUserId(userId.Value);

                var jobSeeker = _jobSeekerProfileService.GetAll().FirstOrDefault(js => js.UserId == userId);
                if (jobSeeker != null)
                {
                    ViewBag.SavedJobIds = _savedJobService.GetAll()
                        .Where(s => s.JobSeekerId == jobSeeker.Id)
                        .Select(s => s.JobPostId)
                        .ToList();
                }
            }

            return View(model);
        }

        [HttpGet]
        public IActionResult Details(Guid id)
        {
            var job = _jobPostService.GetJobWithCompany(id);
            if (job == null)
            {
                return NotFound();
            }

            Guid? userId = null;
            try { userId = _userService.GetLoggedInUser(); } catch { }

            if (userId.HasValue)
            {
                var jobSeeker = _jobSeekerProfileService.GetAll().FirstOrDefault(js => js.UserId == userId);
                if (jobSeeker != null)
                {
                    ViewBag.IsSaved = _savedJobService.GetAll()
                        .Any(s => s.JobSeekerId == jobSeeker.Id && s.JobPostId == id);

                    ViewBag.HasApplied = _applicationService.GetAll()
                        .Any(a => a.JobSeekerId == jobSeeker.Id && a.JobPostId == id);

                    // 🟢 إضافة: جلب الـ ApplicationId لعرض زر "View Application Status"
                    if (ViewBag.HasApplied)
                    {
                        var applicationId = _applicationService.GetApplicationId(userId.Value, id);
                        ViewBag.ApplicationId = applicationId;
                    }
                }
            }

            // 🟢 الجديد: جلب اسم الشركة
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

    }
}