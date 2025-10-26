using BL.Contracts;
using BL.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace PortalSystemProject.Areas.admin.Controllers
{
    [Area("admin")]
   [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {

        private readonly IUserService _roleService;

        public AdminController(IUserService roleService)
        {
            _roleService = roleService;
        }

        public IActionResult Pagebody()
        {
            return View();
        }

        [HttpGet]
        public IActionResult AddRole()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SaveRole(RoleDto roleDto)
        {
            if (ModelState.IsValid)
            {
                var result = await _roleService.AddRoleAsync(roleDto);

                if (result.Success)
                {
                    TempData["SuccessMessage"] = "Role added successfully!";
                    return RedirectToAction("AllRoles");
                }


                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError("", error);
                }
            }

            return View("AddRole", roleDto);
        }


        

    }
}
