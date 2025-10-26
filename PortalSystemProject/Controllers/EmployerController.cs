using BL.Contracts;
using BL.Dtos;
using BL.Services;
using Domains;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Linq;

namespace PortalSystemProject.Controllers
{
    [Authorize(Roles = "Employer")]
    public class EmployerController : Controller
    {
        private readonly IJobPostRepository _jobPostService;
        private readonly IEmployerProfileRepository _employerProfileService;
        private readonly ICompanyRepository _companyService;
        private readonly IJobCategoryRepository _jobCategoryService;
        private readonly IJobTypeRepository _jobTypeService;
        private readonly IUserService _userService;
        private readonly IApplicationRepository _applicationService;
        private readonly ICVFileRepository _cvFileService;
        public EmployerController(
            IJobPostRepository jobPostService,
            IEmployerProfileRepository employerProfileService,
            ICompanyRepository companyService,
            IJobCategoryRepository jobCategoryService,
            IJobTypeRepository jobTypeService,
            IApplicationRepository applicationService,
            ICVFileRepository cvFileService,
            IUserService userService)
        {
            _jobPostService = jobPostService;
            _employerProfileService = employerProfileService;
            _companyService = companyService;
            _jobCategoryService = jobCategoryService;
            _jobTypeService = jobTypeService;
            _applicationService = applicationService;
            _cvFileService = cvFileService;
            _userService = userService;
        }

        #region Helper Methods

        /// <summary>
        /// Get the company ID for the logged-in employer
        /// </summary>
        private Guid? GetEmployerCompanyId()
        {
            var userId = _userService.GetLoggedInUser();
            var employerProfile = _employerProfileService.GetAll()
                .FirstOrDefault(e => e.UserId == userId);

            return employerProfile?.CompanyId;
        }

        /// <summary>
        /// Check if employer has an approved company
        /// </summary>
        private bool HasApprovedCompany()
        {
            var companyId = GetEmployerCompanyId();
            if (!companyId.HasValue) return false;

            var company = _companyService.GetById(companyId.Value);
            return company != null && company.Status == Domains.CompanyStatus.Approved;
        }

        /// <summary>
        /// Populate ViewBag with dropdown data
        /// </summary>
        private void PopulateDropdowns()
        {
            ViewBag.JobCategories = new SelectList(
                _jobCategoryService.GetAll(),
                "Id",
                "Name"
            );

            ViewBag.JobTypes = new SelectList(
                _jobTypeService.GetAll(),
                "Id",
                "Name"
            );
        }
        /// <summary>
        /// Helper method to determine content type based on file extension
        /// </summary>
        //private string GetContentType(string filePath)
        //{
        //    var extension = Path.GetExtension(filePath).ToLowerInvariant();
        //    return extension switch
        //    {
        //        ".pdf" => "application/pdf",
        //        ".doc" => "application/msword",
        //        ".docx" => "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
        //        ".xls" => "application/vnd.ms-excel",
        //        ".xlsx" => "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
        //        ".txt" => "text/plain",
        //        _ => "application/octet-stream"
        //    };
        //}

        /// <summary>
        /// Helper method to determine content type based on file name
        /// </summary>
        private string GetContentTypeFromFileName(string fileName)
        {
            var extension = Path.GetExtension(fileName).ToLowerInvariant();
            return extension switch
            {
                ".pdf" => "application/pdf",
                ".doc" => "application/msword",
                ".docx" => "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
                ".xls" => "application/vnd.ms-excel",
                ".xlsx" => "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                ".txt" => "text/plain",
                ".jpg" => "image/jpeg",
                ".jpeg" => "image/jpeg",
                ".png" => "image/png",
                _ => "application/octet-stream"
            };
        }
        #endregion

        #region Job Post CRUD

        // GET: Employer/Index
        public IActionResult Index()
        {
            // ✅ 1. نجيب الشركة المرتبطة بالـ Employer الحالي
            var companyId = GetEmployerCompanyId();

            if (!companyId.HasValue)
            {
                TempData["ErrorMessage"] = "You need to create a company first.";
                return RedirectToAction("CreateCompany", "Company");
            }

            // ✅ 2. نجيب كل الوظائف بتاعة الشركة (مهما كانت الحالة)
            var jobPosts = _jobPostService.GetJobPostsByCompanyId(companyId.Value).ToList();

            // ✅ 3. لو مفيش وظائف خالص
            if (!jobPosts.Any())
            {
                TempData["InfoMessage"] = "You don’t have any job posts yet.";
            }

            // ❌ مفيش Redirect هنا خالص
            // ✅ 4. بنرجع كل الوظائف (Pending / Approved / Rejected) إلى الـ View
            return View(jobPosts);
        }



        // GET: Employer/Create
        [HttpGet]
        public IActionResult Create()
        {
            if (!HasApprovedCompany())
            {
                TempData["ErrorMessage"] = "Your company must be approved before posting jobs.";
                return RedirectToAction("Index");
            }

            PopulateDropdowns();

            var model = new JobPostDto
            {
                IsActive = true,
                Currency = "EGP"
            };

            return View(model);
        }

        // POST: Employer/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(JobPostDto model)
        {
            if (!ModelState.IsValid)
            {
                PopulateDropdowns();
                return View(model);
            }

            var companyId = GetEmployerCompanyId();
            if (!companyId.HasValue)
            {
                TempData["ErrorMessage"] = "Company not found.";
                return RedirectToAction("Index");
            }

            // Set required fields
            model.CompanyId = companyId.Value;
            model.CreatedByUserId = _userService.GetLoggedInUser();
            model.PublishedAt = DateTime.Now;

            var result = _jobPostService.Add(model);

            if (result)
            {
                TempData["SuccessMessage"] = "Job post created successfully!";
                return RedirectToAction("Index");
            }

            TempData["ErrorMessage"] = "Failed to create job post.";
            PopulateDropdowns();
            return View(model);
        }


        public IActionResult PendingApproval()
        {
            return View();
        }

        public IActionResult JobRejected()
        {
            return View();
        }

        // GET: Employer/Edit/5
        [HttpGet]
        public IActionResult Edit(Guid id)
        {
            var jobPost = _jobPostService.GetById(id);

            if (jobPost == null)
            {
                TempData["ErrorMessage"] = "Job post not found.";
                return RedirectToAction("Index");
            }

            // Check ownership
            var userId = _userService.GetLoggedInUser();
            if (!_jobPostService.IsJobPostOwnedByUser(id, userId))
            {
                TempData["ErrorMessage"] = "You don't have permission to edit this job post.";
                return RedirectToAction("Index");
            }

            PopulateDropdowns();
            return View(jobPost);
        }

        // POST: Employer/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(JobPostDto model)
        {
            if (!ModelState.IsValid)
            {
                PopulateDropdowns();
                return View(model);
            }

            // Verify ownership
            var userId = _userService.GetLoggedInUser();
            if (!_jobPostService.IsJobPostOwnedByUser(model.Id, userId))
            {
                TempData["ErrorMessage"] = "You don't have permission to edit this job post.";
                return RedirectToAction("Index");
            }

            var result = _jobPostService.Update(model);

            if (result)
            {
                TempData["SuccessMessage"] = "Job post updated successfully!";
                return RedirectToAction("Index");
            }

            TempData["ErrorMessage"] = "Failed to update job post.";
            PopulateDropdowns();
            return View(model);
        }

        // GET: Employer/Details/5
        [HttpGet]
        public IActionResult Details(Guid id)
        {
            var jobPost = _jobPostService.GetById(id);

            if (jobPost == null)
            {
                TempData["ErrorMessage"] = "Job post not found.";
                return RedirectToAction("Index");
            }

            // Check ownership
            var userId = _userService.GetLoggedInUser();
            if (!_jobPostService.IsJobPostOwnedByUser(id, userId))
            {
                TempData["ErrorMessage"] = "You don't have permission to view this job post.";
                return RedirectToAction("Index");
            }

            return View(jobPost);
        }

        // GET: Employer/Delete/5
        [HttpGet]
        public IActionResult Delete(Guid id)
        {
            var jobPost = _jobPostService.GetById(id);

            if (jobPost == null)
            {
                TempData["ErrorMessage"] = "Job post not found.";
                return RedirectToAction("Index");
            }

            // Check ownership
            var userId = _userService.GetLoggedInUser();
            if (!_jobPostService.IsJobPostOwnedByUser(id, userId))
            {
                TempData["ErrorMessage"] = "You don't have permission to delete this job post.";
                return RedirectToAction("Index");
            }

            return View(jobPost);
        }

        // POST: Employer/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(Guid id)
        {
            // Verify ownership
            var userId = _userService.GetLoggedInUser();
            if (!_jobPostService.IsJobPostOwnedByUser(id, userId))
            {
                TempData["ErrorMessage"] = "You don't have permission to delete this job post.";
                return RedirectToAction("Index");
            }

            // Soft delete using ChangeStatus
            var result = _jobPostService.ChangeStatus(id, 0);

            if (result)
            {
                TempData["SuccessMessage"] = "Job post deleted successfully!";
            }
            else
            {
                TempData["ErrorMessage"] = "Failed to delete job post.";
            }

            return RedirectToAction("Index");
        }

        // POST: Employer/ToggleActive/5
        [HttpPost]
        public IActionResult ToggleActive(Guid id)
        {
            var userId = _userService.GetLoggedInUser();
            if (!_jobPostService.IsJobPostOwnedByUser(id, userId))
            {
                return Json(new { success = false, message = "Unauthorized" });
            }

            var result = _jobPostService.ToggleActiveStatus(id);

            if (result)
            {
                return Json(new { success = true, message = "Status updated successfully" });
            }

            return Json(new { success = false, message = "Failed to update status" });
        }


        // GET: Employer/Applications/{jobPostId}
        [HttpGet]
        public IActionResult Applications(Guid id)
        {
            var userId = _userService.GetLoggedInUser();

            // Verify ownership
            if (!_jobPostService.IsJobPostOwnedByUser(id, userId))
            {
                TempData["ErrorMessage"] = "You don't have permission to view these applications.";
                return RedirectToAction("Index");
            }

            var jobPost = _jobPostService.GetById(id);
            var applications = _applicationService.GetApplicationsByJobPostId(id);
            var statistics = _applicationService.GetJobPostStatistics(id);

            ViewBag.JobPost = jobPost;
            ViewBag.Statistics = statistics;

            return View(applications);
        }

        #endregion

        #region Application Management (ADD THIS SECTION)

        // GET: Employer/ApplicationDetails/{applicationId}
        [HttpGet]
        public IActionResult ApplicationDetails(Guid id)
        {
            var application = _applicationService.GetById(id);
            if (application == null)
            {
                TempData["ErrorMessage"] = "Application not found.";
                return RedirectToAction("Index");
            }

            // Verify ownership through job post
            var userId = _userService.GetLoggedInUser();
            var jobPost = _jobPostService.GetById(application.JobPostId);

            if (!_jobPostService.IsJobPostOwnedByUser(jobPost.Id, userId))
            {
                TempData["ErrorMessage"] = "You don't have permission to view this application.";
                return RedirectToAction("Index");
            }

            ViewBag.JobPost = jobPost;
            return View(application);
        }

        // POST: Employer/UpdateApplicationStatus
        [HttpPost]
        public IActionResult UpdateApplicationStatus(Guid applicationId, int status)
        {
            var application = _applicationService.GetById(applicationId);
            if (application == null)
            {
                return Json(new { success = false, message = "Application not found" });
            }

            // Verify ownership
            var userId = _userService.GetLoggedInUser();
            if (!_jobPostService.IsJobPostOwnedByUser(application.JobPostId, userId))
            {
                return Json(new { success = false, message = "Unauthorized" });
            }

            var result = _applicationService.UpdateApplicationStatus(applicationId, status);

            if (result)
            {
                return Json(new { success = true, message = "Status updated successfully" });
            }

            return Json(new { success = false, message = "Failed to update status" });
        }

        // GET: Employer/Analytics/{jobPostId}
        [HttpGet]
        public IActionResult Analytics(Guid id)
        {
            var userId = _userService.GetLoggedInUser();

            // Verify ownership
            if (!_jobPostService.IsJobPostOwnedByUser(id, userId))
            {
                TempData["ErrorMessage"] = "You don't have permission to view analytics for this job post.";
                return RedirectToAction("Index");
            }

            var jobPost = _jobPostService.GetById(id);
            var statistics = _applicationService.GetJobPostStatistics(id);
            var applications = _applicationService.GetApplicationsByJobPostId(id);

            ViewBag.JobPost = jobPost;
            ViewBag.Statistics = statistics;
            ViewBag.Applications = applications;

            return View();
        }

        /// <summary>
        /// Download CV file for an application
        /// If using Azure Blob Storage, redirects to the blob URL
        /// If using local storage, downloads the file
        /// </summary>
        [HttpGet]
        public IActionResult DownloadCV(Guid applicationId)
        {
            var application = _applicationService.GetById(applicationId);
            if (application == null || !application.CVFileId.HasValue)
            {
                TempData["ErrorMessage"] = "CV file not found.";
                return RedirectToAction("ApplicationDetails", new { id = applicationId });
            }

            // Verify ownership through job post
            var userId = _userService.GetLoggedInUser();
            if (!_jobPostService.IsJobPostOwnedByUser(application.JobPostId, userId))
            {
                TempData["ErrorMessage"] = "You don't have permission to download this CV.";
                return RedirectToAction("Index");
            }

            // Get CV file from repository
            var cvFile = _cvFileService.GetById(application.CVFileId.Value);
            if (cvFile == null || string.IsNullOrEmpty(cvFile.BlobUrl))
            {
                TempData["ErrorMessage"] = "CV file URL not found.";
                return RedirectToAction("ApplicationDetails", new { id = applicationId });
            }

            // If BlobUrl is a full URL (Azure Blob Storage or external), redirect to it
            if (cvFile.BlobUrl.StartsWith("http://") || cvFile.BlobUrl.StartsWith("https://"))
            {
                return Redirect(cvFile.BlobUrl);
            }

            // If it's a relative path (local storage), serve the file
            var fullPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", cvFile.BlobUrl.TrimStart('/'));

            if (!System.IO.File.Exists(fullPath))
            {
                TempData["ErrorMessage"] = "CV file not found on server.";
                return RedirectToAction("ApplicationDetails", new { id = applicationId });
            }

            // Read file and return
            try
            {
                var fileBytes = System.IO.File.ReadAllBytes(fullPath);
                var fileName = cvFile.FileName ?? Path.GetFileName(fullPath);
                var contentType = GetContentTypeFromFileName(fileName);

                return File(fileBytes, contentType, fileName);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error downloading file: {ex.Message}";
                return RedirectToAction("ApplicationDetails", new { id = applicationId });
            }
        }

        /// <summary>
        /// View CV file in browser (opens instead of downloading)
        /// </summary>
        [HttpGet]
        public IActionResult ViewCV(Guid applicationId)
        {
            var application = _applicationService.GetById(applicationId);
            if (application == null || !application.CVFileId.HasValue)
            {
                TempData["ErrorMessage"] = "CV file not found.";
                return RedirectToAction("ApplicationDetails", new { id = applicationId });
            }

            // Verify ownership through job post
            var userId = _userService.GetLoggedInUser();
            if (!_jobPostService.IsJobPostOwnedByUser(application.JobPostId, userId))
            {
                TempData["ErrorMessage"] = "You don't have permission to view this CV.";
                return RedirectToAction("Index");
            }

            // Get CV file from repository
            var cvFile = _cvFileService.GetById(application.CVFileId.Value);
            if (cvFile == null || string.IsNullOrEmpty(cvFile.BlobUrl))
            {
                TempData["ErrorMessage"] = "CV file URL not found.";
                return RedirectToAction("ApplicationDetails", new { id = applicationId });
            }

            // Redirect to the file URL (works for both blob storage and local files)
            return Redirect(cvFile.BlobUrl);
        }

        /// <summary>
        /// Get application count breakdown for analytics
        /// </summary>
        [HttpGet]
        public IActionResult GetApplicationStats(Guid jobPostId)
        {
            var userId = _userService.GetLoggedInUser();

            if (!_jobPostService.IsJobPostOwnedByUser(jobPostId, userId))
            {
                return Json(new { success = false, message = "Unauthorized" });
            }

            var stats = _applicationService.GetJobPostStatistics(jobPostId);

            return Json(new
            {
                success = true,
                data = new
                {
                    stats.TotalApplications,
                    stats.PendingApplications,
                    stats.ReviewedApplications,
                    stats.AcceptedApplications,
                    stats.RejectedApplications,
                    stats.AcceptanceRate,
                    stats.RejectionRate
                }
            });
        }



        #endregion
    }
}

