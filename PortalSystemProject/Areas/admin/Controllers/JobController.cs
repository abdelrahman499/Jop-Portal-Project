using BL.Contracts;
using BL.Dtos;
using BL.Services;
using Domains;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace PortalSystemProject.Areas.admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class JobController : Controller
    {
        private readonly IJobPostRepository _jobPostService;
        private readonly IJobCategoryRepository _jobCategory;
        private readonly IJobTypeRepository _jobtype;

        public JobController(IJobPostRepository jobPostService, IJobCategoryRepository jobCategory, IJobTypeRepository jobtype)
        {
            _jobPostService = jobPostService;
            _jobCategory = jobCategory;
            _jobtype = jobtype;
        }

        // ✅ عرض كل الـ Job Posts
        [HttpGet]
        public IActionResult Index()
        {
            var jobs = _jobPostService.GetAllWithIncludes();
            return View(jobs);
        }

        // ✅ تفاصيل وظيفة معينة
        public IActionResult Details(Guid id)
        {
            var job = _jobPostService.GetJobWithCompany(id);
            if (job == null)
                return NotFound();

            return View(job);
        }

        // ✅ Approve وظيفة
        [HttpPost]
        public IActionResult Approve(Guid id)
        {
            var job = _jobPostService.GetById(id);
            if (job == null)
                return NotFound();

            job.Status = JobStatus.Approved;
            _jobPostService.Update(job);

            TempData["SuccessMessage"] = "Job post approved successfully!";
            return RedirectToAction("Index");
        }

        // ❌ Reject وظيفة
        [HttpPost]
        public IActionResult Reject(Guid id)
        {
            var job = _jobPostService.GetById(id);
            if (job == null)
                return NotFound();

            job.Status = JobStatus.Rejected;
            _jobPostService.Update(job);

            TempData["ErrorMessage"] = "Job post rejected!";
            return RedirectToAction("Index");
        }


        public IActionResult AllCategory()
        {
            try
            {
              var cats =  _jobCategory.GetAll();
                return View(cats);

            }
            catch(Exception ex)
            {
                throw new Exception(ex.Message);
            }
  
            
        }


        [HttpGet]
        public IActionResult AddCategory()
        {
           return View();
        }

        [HttpPost]  
        public IActionResult AddCategory(JobCategoryDto category)
        {
            try
            {
                _jobCategory.Add(category);
                return RedirectToAction("AllCategory");

            }
            catch (Exception ex) 
            {
                throw new Exception(ex.Message);
            }
          
        }

        [HttpGet]
        public IActionResult EditCategory(Guid id)
        {
            try
            {
                var category = _jobCategory.GetById(id);
                return View(category);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        [HttpPost]
        public IActionResult EditCategory(JobCategoryDto category)
        {
            try
            { _jobCategory.Update(category);
                return RedirectToAction("AllCategory");
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        [HttpPost]
        public IActionResult DeleteCategory(Guid id)
        {
            try
            {
                _jobCategory.ChangeStatus(id);
                return RedirectToAction("AllCategory");
            }
            catch (Exception ex) 
            {
                throw new Exception(ex.Message);
            }
        }
        // job type crud
        public IActionResult AllTypes()
        {
            try
            {
              var types =  _jobtype.GetAll();
                return View(types);

            }
            catch(Exception ex)
            {
                throw new Exception(ex.Message);
            }
  
            
        }


        [HttpGet]
        public IActionResult AddType()
        {
           return View();
        }

        [HttpPost]  
        public IActionResult AddType(JobTypeDto Type)
        {
            try
            {
                _jobtype.Add(Type);
                return RedirectToAction("AllTypes");

            }
            catch (Exception ex) 
            {
                throw new Exception(ex.Message);
            }
          
        }

        [HttpGet]
        public IActionResult EditType(Guid id)
        {
            try
            {
                var type = _jobtype.GetById(id);
                return View(type);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        [HttpPost]
        public IActionResult EditType(JobTypeDto type)
        {
            try
            { _jobtype.Update(type);
                return RedirectToAction("AllTypes");
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        [HttpPost]
        public IActionResult DeleteType(Guid id)
        {
            try
            {
                _jobtype.ChangeStatus(id);
                return RedirectToAction("AllTypes");
            }
            catch (Exception ex) 
            {
                throw new Exception(ex.Message);
            }
        }
    }
}
