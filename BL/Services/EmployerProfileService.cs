using AutoMapper;
using BL.Contracts;
using BL.Dtos;
using DAL.Contracts;
using DAL.DbContext;
using Domains;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Services
{
    public class EmployerProfileService : BaseService<EmployerProfile,EmployerProfileDto>, IEmployerProfileRepository
    {
        private readonly PortalContext _context;
        public EmployerProfileService(PortalContext context,ITableRepository<EmployerProfile> repo, IMapper mapper, IUserService userService) : base(repo, mapper, userService)
        {
            _context = context;
        }

        public bool AddWithCompany(EmployerProfile entity, Guid companyId)
        {
            try
            {
                // اربط الـ Company قبل الحفظ
                entity.CompanyId = companyId;
                entity.CreatedDate = DateTime.Now;
                _context.Add(entity);
                _context.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error saving EmployerProfile: {ex.Message}", ex);
            }
        }

        public bool AddWithCompany(EmployerProfileDto entity, Guid companyId)
        {
            throw new NotImplementedException();
        }


        public EmployerProfile? GetByUserId(Guid userId)
        {
            return _context.EmployerProfiles
                           .Include(e => e.Company) // optional, if you want the company navigation property
                           .FirstOrDefault(e => e.UserId == userId);
        }



    }
}
