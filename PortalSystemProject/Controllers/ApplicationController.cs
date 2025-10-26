using BL.Contracts;
using BL.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PortalSystemProject.View_Models; // Assuming ApplyViewModel is here
using System.Security.Claims;
using System;
using System.Linq;

namespace PortalSystemProject.Controllers
{
    // Restricts access to authenticated Job Seekers only

    [Authorize(Roles = "User")]
    public class ApplicationController : Controller
    {
        private readonly IJobPostRepository _jobPostService;
        private readonly IApplicationRepository _applicationService;
        private readonly IJobSeekerProfileRepository _jobSeekerProfileService;

        public ApplicationController(
            IJobPostRepository jobPostService,
            IApplicationRepository applicationService,
            IJobSeekerProfileRepository jobSeekerProfileService)
        {
            _jobPostService = jobPostService;
            _applicationService = applicationService;
            _jobSeekerProfileService = jobSeekerProfileService;
        }

        // Helper method to retrieve the current authenticated User ID
        private Guid GetCurrentUserId()
        {
            // Tries to get the standard user identifier claim
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userIdClaim))
            {
                // Fallback to a custom "UserId" claim if NameIdentifier is not used
                userIdClaim = User.Claims.FirstOrDefault(c => c.Type == "UserId")?.Value;
            }

            if (string.IsNullOrEmpty(userIdClaim))
            {
                // Should not happen if [Authorize] is used correctly
                throw new UnauthorizedAccessException("User is not authenticated or UserId claim is missing.");
            }
            return Guid.Parse(userIdClaim);
        }

        // 1. [GET] Action to display the application form
        // URL: /Application/Apply/{id}
        [HttpGet]
        public IActionResult Apply(Guid id)
        {
            // 💡 التعديل: التحقق من وجود الـ Profile قبل أي شيء آخر
            var userId = GetCurrentUserId();
            var jobSeekerProfile = _jobSeekerProfileService.GetProfileByUserId(userId);

            // **إذا كان الملف الشخصي غير موجود أو غير مكتمل**
            if (jobSeekerProfile == null || jobSeekerProfile.Id == Guid.Empty /* يمكنك إضافة شروط أخرى لاكتمال الملف */)
            {
                TempData["ErrorMessage"] = "Please complete your profile details before applying for jobs.";

                // 💡 إعادة التوجيه إلى صفحة عرض الملف الشخصي لـ JobSeeker
                // يفترض أن هناك JobSeekerController يحتوي على Profile Action
                return RedirectToAction("Profile", "JobSeekerProfile");
            }


            var appliedJobIds = _applicationService.GetAppliedJobPostIdsByUserId(userId);
            if (appliedJobIds.Contains(id))
            {
                TempData["ErrorMessage"] = "You have already applied for this job.";
                return RedirectToAction("Details", "JobSeeker", new { id = id });
            }
            // 1. Get Job Details
            var jobPost = _jobPostService.GetById(id);
            if (jobPost == null)
            {
                TempData["ErrorMessage"] = "Job post not found.";
                return RedirectToAction("Index", "JobSeeker");
            }

            // 2. Fetch Existing CVs
            var existingCVs = _jobSeekerProfileService.GetCVsByUserId(userId);

            // 3. إنشاء الـ ViewModel
            var model = new ApplyViewModel
            {
                JobPostId = jobPost.Id,
                JobTitle = jobPost.Title ?? "Unknown Job",
                ExistingCVs = existingCVs
            };

            return View(model);
        }

        // 2. [POST] Action to process the application submission
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Apply(ApplyViewModel model)
        {
            try
            {
                // Re-populate data if validation fails
                if (!ModelState.IsValid)
                {
                    var jobPost = _jobPostService.GetById(model.JobPostId);
                    if (jobPost == null) return NotFound();
                    model.JobTitle = jobPost.Title;

                    // Re-fetch CVs list
                    model.ExistingCVs = _jobSeekerProfileService.GetCVsByUserId(GetCurrentUserId());

                    return View(model);
                }

                var userId = GetCurrentUserId();

                // 1. التحقق من حالة التقديم كإجراء أمان إضافي
                var appliedJobIds = _applicationService.GetAppliedJobPostIdsByUserId(userId);
                if (appliedJobIds.Contains(model.JobPostId))
                {
                    TempData["ErrorMessage"] = "You have already applied for this job. Duplicate application prevented.";
                    // التوجيه إلى صفحة التفاصيل أو القائمة
                    return RedirectToAction("Details", "JobSeeker", new { id = model.JobPostId });
                }

                // **[MODIFICATION: Retrieve JobSeekerProfile ID]**
                var jobSeekerProfile = _jobSeekerProfileService.GetProfileByUserId(GetCurrentUserId());

                if (jobSeekerProfile == null)
                {
                    TempData["ErrorMessage"] = "Job Seeker profile not found. Please complete your profile before applying.";
                    return RedirectToAction("Index", "JobSeeker");
                }

                // Create Application DTO
                var applicationDto = new ApplicationDto
                {
                    JobPostId = model.JobPostId,
                    ApplicantUserId = GetCurrentUserId(),
                    JobSeekerId = jobSeekerProfile.Id, // Map the retrieved JobSeekerProfile ID
                    CoverLetter = model.CoverLetter,
                    CVFileId = model.SelectedCVFileId,
                    AppliedAt = DateTime.Now,
                    Status = 1 // 1: Pending 
                };

                // Save the application
                _applicationService.Add(applicationDto);

                TempData["SuccessMessage"] = $"Successfully applied for the job: {model.JobTitle}!";

                return RedirectToAction("MyApplications", "Application");
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "An unexpected error occurred while processing your application. Please try again.";

                // في حالة فشل غير متوقع، نعود إلى نفس الصفحة مع رسالة خطأ
                model.ExistingCVs = _jobSeekerProfileService.GetCVsByUserId(GetCurrentUserId());
                return View("Apply", model);
            }
        }
        [HttpGet]
        public IActionResult MyApplications()
        {
            try
            {
                var userId = GetCurrentUserId();

                // استخدام الـ Service الجديد
                var myApplications = _applicationService.GetApplicationsByUserId(userId);

                if (!myApplications.Any())
                {
                    TempData["InfoMessage"] = "You haven't applied to any jobs yet.";
                }

                return View(myApplications);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "An error occurred while loading your applications.";
                return RedirectToAction("Index", "JobSeeker");
            }
        }
    }
}