using BL.Dtos;
using System.Collections.Generic;

namespace PortalSystemProject.View_Models
{
    public class JobSearchVM
    {
        // 💡 متغيرات الفرز (Sorting)
        public string SortBy { get; set; } = "Date"; // القيم المتاحة: "Date", "Salary", "Title"
        public string SortOrder { get; set; } = "desc"; // القيم المتاحة: "asc" (تصاعدي) أو "desc" (تنازلي)

        // 💡 متغيرات التقسيم (Pagination)
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 9; // عدد الوظائف المعروضة في كل صفحة 

        // 💡 نتائج الاستعلام
        public PagedResult<JobPostDto>? PagedJobs { get; set; } = new PagedResult<JobPostDto>();

        // 💡 البيانات المساعدة (بقيناها احتياطاً)
        public List<JobCategoryDto>? Categories { get; set; }
    }
} 
