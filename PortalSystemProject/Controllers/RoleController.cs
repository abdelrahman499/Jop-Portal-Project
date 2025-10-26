using BL.Contracts;
using BL.Dtos;
using Domains.UserModel;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using PortalSystemProject.Models;
using System.Diagnostics;
using System.Net.WebSockets;

namespace PortalSystemProject.Controllers
{
    public class RoleController : Controller
    {
        private readonly ICompanyRepository _company;

        public RoleController(ICompanyRepository company)
        {
            _company = company;
        }


        public IActionResult Add(CompanyDto company)
        {
            _company.Add(company);
            return View();
        }


























        //private readonly UserManager<ApplicationUser> _userManager;
        //private readonly SignInManager<ApplicationUser> _signInManager;
        //private readonly RoleManager<IdentityRole<Guid>> _roleManager;

        //public RoleController(
        //    UserManager<ApplicationUser> userManager,
        //    SignInManager<ApplicationUser> signInManager,
        //    RoleManager<IdentityRole<Guid>> roleManager)
        //{
        //    this._userManager = userManager;
        //    this._signInManager = signInManager;
        //    this._roleManager = roleManager;
        //}


        //[HttpGet]
        //public IActionResult SelectRole()
        //{
        //    var addUserVm = new RoleDto()
        //    {
        //        Roles = _roleManager.Roles.Where(k => k.Name != "Admin").Select(r => r.Name).ToList()
        //    };

        //    return View(addUserVm);
        //}

        //[HttpPost]
        //public IActionResult SelectRole(RoleDto addUserVm)
        //{
        //    if (string.IsNullOrEmpty(addUserVm.RoleName))
        //    {
        //        ModelState.AddModelError("RoleName", "Please Select (Role)");
        //        addUserVm.Roles = _roleManager.Roles.Select(r => r.Name).ToList();
        //        return View(addUserVm);
        //    }

        //    switch (addUserVm.RoleName.ToLower())
        //    {
        //        case "user":
        //            return RedirectToAction("Register", "Account");

        //        case "emplooyer":
        //            return RedirectToAction("AddCompany", "Company");

        //        default:
        //            return RedirectToAction("Index", "Home");
        //    }
        //}




    }
}
