using BL.Contracts;
using BL.Dtos;
using DAL.DbContext;
using Domains;
using Domains.UserModel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PortalSystemProject.Models;

namespace PortalSystemProject.Controllers
{
    [Authorize(Roles = "User")]
    public class JobSeekerProfileController : Controller
    {
        private readonly IJobSeekerProfileRepository _profileService;
        private readonly IUserService _userService;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly PortalContext _context;
        private readonly ICVFileRepository _cvFileService;

        public JobSeekerProfileController(
            IJobSeekerProfileRepository profileService,
            IUserService userService,
            UserManager<ApplicationUser> userManager,
            PortalContext context,
            ICVFileRepository cvFileService)
        {
            _profileService = profileService;
            _userService = userService;
            _userManager = userManager;
            _context = context;
            _cvFileService = cvFileService;
        }

        public IActionResult Profile()
        {
            var userId = _userService.GetLoggedInUser();

            var profile = _context.JobSeekerProfiles
                .Include(p => p.User)
                .FirstOrDefault(p => p.UserId == userId);

            if (profile == null)
            {
                profile = new Domains.JobSeekerProfile
                {
                    UserId = userId,
                    Headline = "",
                    Summary = "",
                    Country = "",
                    City = "",
                    YearsOfExperience = 0
                };
                _context.JobSeekerProfiles.Add(profile);
                _context.SaveChanges();
            }

            var cvFile = _context.CVFiles
                .Where(cv => cv.JobSeekerId == profile.Id)
                .FirstOrDefault();

            var model = new JobSeekerProfileDto
            {
                Id = profile.Id,
                UserId = profile.UserId,
                Headline = profile.Headline,
                Summary = profile.Summary,
                Country = profile.Country,
                City = profile.City,
                YearsOfExperience = profile.YearsOfExperience,
                User = profile.User == null ? null : new ApplicationUserDto
                {
                    Id = profile.User.Id,
                    Email = profile.User.Email,
                    UserName = profile.User.UserName,
                    Phone = profile.User.PhoneNumber
                },

                CVFileName = cvFile?.FileName,
                CVUrl = cvFile?.BlobUrl
            };

            return View(model);
        }


        // GET
        public IActionResult Edit()
        {
            var userId = _userService.GetLoggedInUser();

            var profile = _context.JobSeekerProfiles
                .Include(p => p.User)
                .FirstOrDefault(p => p.UserId == userId);

            if (profile == null)
                return RedirectToAction("Profile");

            var model = new EditJobSeekerProfileViewModel
            {
                Profile = new JobSeekerProfileDto
                {
                    Id = profile.Id,
                    UserId = profile.UserId,
                    Headline = profile.Headline,
                    Summary = profile.Summary,
                    Country = profile.Country,
                    City = profile.City,
                    YearsOfExperience = profile.YearsOfExperience,
                    Email = profile.User.Email,
                    Phone = profile.User.PhoneNumber,
                    UserName = profile.User.UserName
                }
            };

            return View(model);
        }

        // POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(EditJobSeekerProfileViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var userId = _userService.GetLoggedInUser();

            var profile = await _context.JobSeekerProfiles
                .Include(p => p.User)
                .Include(p => p.CVFiles)
                .FirstOrDefaultAsync(p => p.UserId == userId);

            if (profile == null)
                return RedirectToAction("Profile");

            
            // Email uniqueness
            if (!string.IsNullOrWhiteSpace(model.Profile.Email))
            {
                var otherByEmail = await _userManager.Users
                    .Where(u => u.Id != profile.User.Id && u.Email == model.Profile.Email)
                    .FirstOrDefaultAsync();

                if (otherByEmail != null)
                    ModelState.AddModelError("Profile.Email", "This email is already in use.");
            }

            // Phone uniqueness  — only if phone provided
            if (!string.IsNullOrWhiteSpace(model.Profile.Phone))
            {
                var otherByPhone = await _userManager.Users
                    .Where(u => u.Id != profile.User.Id && u.PhoneNumber == model.Profile.Phone)
                    .FirstOrDefaultAsync();

                if (otherByPhone != null)
                    ModelState.AddModelError("Profile.Phone", "This phone number is already in use.");
            }

            // Username uniqueness
            if (!string.IsNullOrWhiteSpace(model.Profile.UserName))
            {
                var otherByUserName = await _userManager.Users
                    .Where(u => u.Id != profile.User.Id && u.UserName == model.Profile.UserName)
                    .FirstOrDefaultAsync();

                if (otherByUserName != null)
                    ModelState.AddModelError("Profile.UserName", "This username is already in use.");
            }

            // If any validation errors, return view (no DB/file changes performed)
            if (!ModelState.IsValid)
                return View(model);

           
            // Update profile fields
            profile.Headline = model.Profile.Headline;
            profile.Summary = model.Profile.Summary;
            profile.Country = model.Profile.Country;
            profile.City = model.Profile.City;
            profile.YearsOfExperience = model.Profile.YearsOfExperience;
            profile.UpdatedDate = DateTime.UtcNow;

            // Update user fields on the tracked ApplicationUser instance
            profile.User.Email = model.Profile.Email;
            profile.User.PhoneNumber = model.Profile.Phone;
            profile.User.UserName = model.Profile.UserName;

            var userUpdateResult = await _userManager.UpdateAsync(profile.User);
            if (!userUpdateResult.Succeeded)
            {
                foreach (var e in userUpdateResult.Errors)
                    ModelState.AddModelError(string.Empty, e.Description);

                return View(model);
            }

           
            if (!string.IsNullOrWhiteSpace(model.NewPassword))
            {
                if (model.NewPassword != model.ConfirmPassword)
                {
                    ModelState.AddModelError("ConfirmPassword", "Passwords do not match.");
                    return View(model);
                }

                var removeResult = await _userManager.RemovePasswordAsync(profile.User);
                if (!removeResult.Succeeded)
                {
                    // If RemovePassword fails for some reason, surface errors
                    foreach (var e in removeResult.Errors)
                        ModelState.AddModelError(string.Empty, e.Description);
                    return View(model);
                }

                var addPassResult = await _userManager.AddPasswordAsync(profile.User, model.NewPassword);
                if (!addPassResult.Succeeded)
                {
                    foreach (var e in addPassResult.Errors)
                        ModelState.AddModelError(string.Empty, e.Description);
                    return View(model);
                }
            }

         
            if (model.NewCVFile != null && model.NewCVFile.Length > 0)
            {
                var file = model.NewCVFile;
                var fileName = Path.GetFileName(file.FileName);
                var ext = Path.GetExtension(fileName).ToLowerInvariant();

                if (ext != ".pdf" && ext != ".docx" && ext != ".doc")
                {
                    ModelState.AddModelError("NewCVFile", "Only PDF or DOC/DOCX files are allowed.");
                    return View(model);
                }

                var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", "cvs");
                Directory.CreateDirectory(uploadsFolder);

                var storedFileName = $"{Guid.NewGuid()}{ext}";
                var filePath = Path.Combine(uploadsFolder, storedFileName);

                // Save new file to disk
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                // Remove existing CV records and delete their files
                var existingCvs = _context.CVFiles.Where(cv => cv.JobSeekerId == profile.Id).ToList();
                if (existingCvs.Any())
                {
                    foreach (var old in existingCvs)
                    {
                        try
                        {
                            if (!string.IsNullOrWhiteSpace(old.BlobUrl))
                            {
                                var urlPath = old.BlobUrl.TrimStart('/', '\\');
                                var oldFilePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", urlPath.Replace('/', Path.DirectorySeparatorChar));
                                if (System.IO.File.Exists(oldFilePath))
                                    System.IO.File.Delete(oldFilePath);
                            }
                        }
                        catch
                        {
                        }
                    }

                    _context.CVFiles.RemoveRange(existingCvs);
                }

                //  Add new CV DB record
                var newCv = new CVFile
                {
                    Id = Guid.NewGuid(),
                    JobSeekerId = profile.Id,
                    FileName = fileName,
                    ContentType = file.ContentType ?? "application/octet-stream",
                    BlobUrl = $"/uploads/cvs/{storedFileName}",
                    FileSizeBytes = (int)file.Length,
                    IsPrimary = true,
                    CreatedDate = DateTime.UtcNow,
                    CurrentState = 1,
                    CreatedBy = _userService.GetLoggedInUser()
                };

                _context.CVFiles.Add(newCv);
            }

           
            await _context.SaveChangesAsync();

            TempData["Success"] = "Profile updated successfully!";
            return RedirectToAction("Profile");
        }

    }
}
