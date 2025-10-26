using BL.Contracts;
using BL.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[Authorize(Roles = "Employer")]
public class CompanyController : Controller
{
    private readonly ICompanyRepository _companyService;
    private readonly IUserService _userService;
    private readonly IEmployerProfileRepository _employerProfileService;

    public CompanyController(
        ICompanyRepository companyService,
        IUserService userService,
        IEmployerProfileRepository employerProfileService)
    {
        _companyService = companyService;
        _userService = userService;
        _employerProfileService = employerProfileService;
    }

    [HttpGet]
    public IActionResult CreateCompany()
    {
        return View(new CompanyDto());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult CreateCompany(CompanyDto model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var userId = _userService.GetLoggedInUser();

        // 🔹 اضبط حالة الشركة عند الإنشاء (Pending = 0)
        model.Status = 0;
        model.CreatedAt = DateTime.Now;

        var createdCompany = _companyService.AddAndReturn(model);
        if (createdCompany == null)
        {
            ModelState.AddModelError("", "Failed to create company.");
            return View(model);
        }

        // 🔹 اربط الشركة بالـ EmployerProfile
        var employerProfile = _employerProfileService
            .GetAll()
            .FirstOrDefault(e => e.UserId == userId);
        
        if (employerProfile == null)
        {
            var newProfile = new EmployerProfileDto
            {
                UserId = userId,
                CompanyId = createdCompany.Id,
                JobTitle = "Owner"
            };
            _employerProfileService.Add(newProfile);
        }
        else
        {
            employerProfile.CompanyId = createdCompany.Id;
            _employerProfileService.Update(employerProfile);
        }

        TempData["PendingMessage"] = "Your company is under review. Please wait for admin approval.";
        return RedirectToAction("PendingApproval", "Company");
    }

    // ✅ صفحة توضح إن الشركة تحت المراجعة
    public IActionResult PendingApproval()
    {
        ViewBag.Message = TempData["PendingMessage"];
        return View();
    }

    [HttpGet]
    public IActionResult CompanyRejected()
    {
        ViewBag.Message = "Your company has been rejected by the administrator.";
        return View();
    }
}
