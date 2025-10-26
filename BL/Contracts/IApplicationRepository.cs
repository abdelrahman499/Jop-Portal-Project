using BL.Dtos;
using Domains;
using Domains.UserModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Contracts
{
    public interface IApplicationRepository : IBaseServices<Application, ApplicationDto>
    {
        List<Guid> GetAppliedJobPostIdsByUserId(Guid userId);
        /// <summary>
        /// Get all applications for a specific job post
        /// </summary>
        List<ApplicationDto> GetApplicationsByJobPostId(Guid jobPostId);

        /// <summary>
        /// Get all applications for a specific company
        /// </summary>
        List<ApplicationDto> GetApplicationsByCompanyId(Guid companyId);

        /// <summary>
        /// Update application status
        /// Status: 1=Pending, 2=Reviewed, 3=Accepted, 4=Rejected
        /// </summary>
        bool UpdateApplicationStatus(Guid applicationId, int status);

        /// <summary>
        /// Get statistics for a job post
        /// </summary>
        ApplicationStatisticsDto GetJobPostStatistics(Guid jobPostId);
        IEnumerable<ApplicationDto> GetApplicationsByUserId(Guid userId);

        // جديد: التحقق إذا قدم User على وظيفة معينة
        bool HasUserAppliedToJob(Guid userId, Guid jobPostId);

        // جديد: جلب Application ID بناءً على User و Job
        Guid? GetApplicationId(Guid userId, Guid jobPostId);
}
}
