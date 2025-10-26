using BL.Contracts;
using Domains;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace PortalSystemProject.Areas.admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]

    public class CompanyController : Controller
    {
        private readonly ICompanyRepository _companyService;

        public CompanyController(ICompanyRepository companyService)
        {
            _companyService = companyService;
        }

        public IActionResult ManageCompany()
        {
            var companies = _companyService.GetAll()
                .Where(c => c.Status == 0)
                .ToList();
            return View(companies);
        }


        [HttpPost]
        public IActionResult Approve(Guid id)
        {
            _companyService.ChangeCompanyStatus(id, CompanyStatus.Approved);
            return RedirectToAction("ManageCompany");
        }

        [HttpPost]
        public IActionResult Reject(Guid id)
        {
            _companyService.ChangeCompanyStatus(id, CompanyStatus.Rejected);
            return RedirectToAction("ManageCompany");
        }


    }
}
