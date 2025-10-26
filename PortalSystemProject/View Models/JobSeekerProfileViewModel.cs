using BL.Dtos;
using System.Collections.Generic;

namespace PortalSystemProject.View_Models
{
    public class JobSeekerProfileViewModel
    {
        // 1. بيانات الملف الشخصي الأساسية (من JobSeekerProfileDto)
        public JobSeekerProfileDto? Profile { get; set; }

        // 2. قائمة السير الذاتية المرفوعة (من CVFileDto)
        public List<CVFileDto> CVFiles { get; set; } = new List<CVFileDto>();
    }
}