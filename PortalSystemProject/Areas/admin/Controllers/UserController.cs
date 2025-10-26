using BL.Contracts;
using DAL.DbContext;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace PortalSystemProject.Areas.admin.Controllers
{
    [Area("admin")]
    [Authorize(Roles = "Admin")]
    public class UserController : Controller
    {
        private readonly IUserService _userService;
        private readonly RoleManager<IdentityRole<Guid>> _roleManager;
        PortalContext _context = new PortalContext();

        public UserController(IUserService userService, RoleManager<IdentityRole<Guid>> roleManager)
        {
            _userService = userService;
            _roleManager = roleManager;
        }

        public async Task<IActionResult> Index()
        {
            var users = await _userService.GetAllUsersAsync();
            return View(users);
        }

        [HttpPost]
        public IActionResult ToggleBlock(Guid id)
        {
            var result = _userService.ToggleUserBlock(id);

            TempData["Message"] = result
                ? "✅ User status changed successfully."
                : "❌ User not found.";

            return RedirectToAction("Index");
        }




        #region Delete User
        //public bool SoftDeleteUser(Guid userId, Guid adminUserId)
        //{
        //    using var tx = _context.Database.BeginTransaction();
        //    try
        //    {
        //        // 1. user
        //        var user = _context.Users.Include(u => u.EmployerProfile).FirstOrDefault(u => u.Id == userId);
        //        if (user == null) return false;

        //        // 2. mark related EmployerProfile
        //        var empProfile = _context.EmployerProfiles.FirstOrDefault(e => e.UserId == userId);
        //        if (empProfile != null && !empProfile.IsDeleted)
        //        {
        //            empProfile.IsDeleted = true;
        //            empProfile.DeletedBy = adminUserId;
        //            empProfile.DeletedDate = DateTime.UtcNow;
        //            _context.EmployerProfiles.Update(empProfile);
        //        }

        //        // 3. Companies owned by this employer (if any) -> soft delete
        //        var companies = _context.Companies.Where(c => c.CreatedBy == userId && !c.IsDeleted).ToList();
        //        foreach (var c in companies)
        //        {
        //            c.IsDeleted = true;
        //            c.DeletedBy = adminUserId;
        //            c.DeletedDate = DateTime.UtcNow;
        //            _context.Companies.Update(c);
        //        }

        //        // 4. JobSeekerProfile (if any)
        //        var jobProfile = _context.JobSeekerProfiles.FirstOrDefault(j => j.UserId == userId);
        //        if (jobProfile != null && !jobProfile.IsDeleted)
        //        {
        //            jobProfile.IsDeleted = true;
        //            jobProfile.DeletedBy = adminUserId;
        //            jobProfile.DeletedDate = DateTime.UtcNow;
        //            _context.JobSeekerProfiles.Update(jobProfile);
        //        }

        //        // 5. Other dependent data: CVFiles, Applications, JobPosts, SavedJobs etc.
        //        var apps = _context.Applications.Where(a => a.ApplicantUserId == userId && !a.IsDeleted).ToList();
        //        foreach (var a in apps) { a.IsDeleted = true; a.DeletedBy = adminUserId; a.DeletedDate = DateTime.UtcNow; _context.Applications.Update(a); }

        //        // 6. Finally mark user itself
        //        user.IsDeleted = true;
        //        user.DeletedBy = adminUserId;
        //        user.DeletedDate = DateTime.UtcNow;
        //        _context.Users.Update(user);

        //        _context.SaveChanges();
        //        tx.Commit();
        //        return true;
        //    }
        //    catch (Exception)
        //    {
        //        tx.Rollback();
        //        throw;
        //    }
        //}
        #endregion


    }
}
