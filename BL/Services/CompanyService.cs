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
    public class CompanyService : BaseService<Company, CompanyDto>, ICompanyRepository
    {
       private readonly ITableRepository<Company> _repo;
        public CompanyService(ITableRepository<Company> repo, IMapper mapper, IUserService userService) : base(repo, mapper, userService)
        {
            _repo = repo;
        }

        public bool ChangeCompanyStatus(Guid id, CompanyStatus status)
        {
            var company = _repo.GetById(id);
            if (company == null) return false;
            company.Status = status;
            company.UpdatedDate = DateTime.Now;
            return _repo.Update(company);
        }
    }
}
