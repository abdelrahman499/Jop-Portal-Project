using AutoMapper;
using BL.Contracts;
using DAL.Contracts;
using Domains;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Services
{
    public class BaseService<T,DTO> : IBaseServices<T, DTO> where T : BaseTable
    {
        protected readonly ITableRepository<T> _repo;
        protected readonly IMapper _mapper;
        private readonly IUserService _userService;
        public BaseService(ITableRepository<T> repo, IMapper mapper, IUserService userService)
        {
            _repo = repo;
            _mapper = mapper;
            _userService = userService;
        }
        public List<DTO> GetAll()
        {
            var list = _repo.GetAll();
            return _mapper.Map<List<T>, List<DTO>>(list);
        }

        public DTO? GetById(Guid id)
        {
            var obj = _repo.GetById(id);
            if (obj == null)
            {
                return default; 
            }
            return _mapper.Map<T, DTO>(obj);
        }

        public bool Add(DTO entity)
        {
            var dbObject = _mapper.Map<DTO, T>(entity);
            //dbObject.Id = Guid.NewGuid();
            dbObject.CreatedBy = _userService.GetLoggedInUser();
            dbObject.CurrentState = 1;
            return _repo.Add(dbObject);
        }

        public T AddAndReturn(DTO entity)
        {
            var dbObject = _mapper.Map<DTO, T>(entity);
            dbObject.CreatedBy = _userService.GetLoggedInUser();
            dbObject.CurrentState = 1;

            var addedEntity = _repo.AddAndReturn(dbObject);
            return addedEntity; 
        }


        public bool Update(DTO entity)
        {
            var dbObject = _mapper.Map<DTO, T>(entity);
            dbObject.UpdatedBy = _userService.GetLoggedInUser();
            return _repo.Update(dbObject);
        }



        public bool ChangeStatus(Guid id, int status = 0)
        {
            return _repo.ChangeStatus(id, _userService.GetLoggedInUser(), status);
        }


        public bool Delete(Guid id)
        {
            return _repo.Delete(id);
        }


    }
}
