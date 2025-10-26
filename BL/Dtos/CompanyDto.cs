using BL.Dtos.Base;
using Domains;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Dtos
{
    public class CompanyDto:BaseDto
    {
        [Required]
        public string Name { get; set; } = string.Empty;

        [Required]
        public string Website { get; set; }
        [Required]
        public string Country { get; set; }
        [Required]
        public string City { get; set; }
        [Required]
        public string LogoUrl { get; set; }
        [Required]
        public string Description { get; set; }

        public CompanyStatus Status { get; set; } = CompanyStatus.Pending;       // 1=Approved, 0=Pending
        public DateTime CreatedAt { get; set; }
        

    }
}
