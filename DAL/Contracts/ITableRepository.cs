using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Contracts
{
    public interface ITableRepository<T> where T : class
    {
        T? GetOneBy(Expression<Func<T, bool>> predicate);

        // 2. الدالة المطلوبة للبحث بـ (where) مع تضمين علاقات (Includes)
        T? GetOneBy(Expression<Func<T, bool>> predicate, string[] includes);
        List<T> GetAll();
        T GetById(Guid id);
        bool Add(T entity);
        bool Update(T entity);
        bool Delete(Guid id);
        bool ChangeStatus(Guid id,Guid userId, int status = 0);
        bool Delete(T entity);


        public T AddAndReturn(T entity);
        IQueryable<T> GetFilteredQueryable(Expression<Func<T, bool>>? predicate = null);
        public List<Guid> GetGuidsBy(Expression<Func<T, bool>> predicate, Expression<Func<T, Guid>> selectPredicate);

    }
}
