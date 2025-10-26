using BL.Dtos;
using Domains;
using Domains.UserModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace BL.Contracts
{
    public interface IJobSeekerProfileRepository : IBaseServices<JobSeekerProfile, JobSeekerProfileDto>
    {
        List<CVFileDto> GetCVsByUserId(Guid userId);
        JobSeekerProfileDto? GetProfileByUserId(Guid userId);
        CVFileDto UploadCV(Guid userId, Microsoft.AspNetCore.Http.IFormFile file);
    }
}
