//using BL.Dtos;
//using Domains;
//using Domains.UserModel;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace BL.Contracts
//{
//    public interface IJobPostRepository : IBaseServices<JobPost, JobPostDto>
//    {
//    }
//}
using BL.Dtos;
using Domains;
using System;
using System.Collections.Generic;

namespace BL.Contracts
{
    public interface IJobPostRepository : IBaseServices<JobPost, JobPostDto>
    {

        List<JobPostDto> GetJobPostsByCompanyId(Guid companyId);

        bool ToggleActiveStatus(Guid jobPostId);

        bool IsJobPostOwnedByUser(Guid jobPostId, Guid userId);
 

        PagedResult<JobPostDto> SortingAndPaginate(
            string sortBy,
            string sortOrder,
            int pageNumber,
            int pageSize
        );

        JobPostDto? GetJobWithCompany(Guid id);
        List<JobPostDto> GetAllWithIncludes();
        List<JobPostDto> GetRecentlyPostedJobs(int count = 6);

        // 🟢 الجديدة: Trending Jobs (الأكثر تقديمات)
        List<JobPostDto> GetTrendingJobs(int count = 6);

        // 🟢 الجديدة: Get jobs with application count
        List<JobPostWithStatsDto> GetJobsWithApplicationStats();

    }
}