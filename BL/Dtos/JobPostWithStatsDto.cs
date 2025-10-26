using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Dtos
{
    public class JobPostWithStatsDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; }
        public string CompanyName { get; set; }
        public string City { get; set; }
        public string Country { get; set; }
        public decimal? MinSalary { get; set; }
        public decimal? MaxSalary { get; set; }
        public string Currency { get; set; }
        public DateTime PublishedAt { get; set; }
        public int ApplicationCount { get; set; }
        public bool IsActive { get; set; }

        // Helper property for trending badge
        public bool IsTrending => ApplicationCount >= 3; // إذا كان عنده 5 تقديمات أو أكثر
    }
}
