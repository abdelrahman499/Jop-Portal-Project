using AutoMapper;
using BL.Contracts;
using BL.Dtos;
using DAL.Contracts;
using Domains;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Services
{
    public class SavedJobService : BaseService<SavedJob, SavedJobDto>, ISavedJobRepository
    {
        private readonly ITableRepository<SavedJob> _repo;


        public SavedJobService(ITableRepository<SavedJob> repo, IMapper mapper, IUserService userService) : base(repo, mapper, userService)
        {
            _repo = repo;

        }

        public bool DeleteByJobAndSeeker(Guid jobSeekerId, Guid jobPostId)
        {
            var allSavedJobs = _repo.GetAll();
            var entity = allSavedJobs
                .FirstOrDefault(s => s.JobSeekerId == jobSeekerId && s.JobPostId == jobPostId);

            if (entity == null)
                return false;

            return _repo.Delete(entity);
        }
    
}
}
