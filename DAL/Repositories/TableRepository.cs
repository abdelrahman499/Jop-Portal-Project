#region Original Code
//using DAL.Contracts;
//using DAL.DbContext;
//using DAL.Exceptions;
//using Domains;
//using Microsoft.EntityFrameworkCore;
//using Microsoft.Extensions.Logging;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Linq.Expressions;
//using System.Text;
//using System.Threading.Tasks;

//namespace DAL.Repositories
//{
//    public class TableRepository<T> : ITableRepository<T> where T : BaseTable
//    {
//        private readonly PortalContext _context;
//        private readonly DbSet<T> _dbSet;
//        private readonly ILogger<TableRepository<T>> _logger;
//        public TableRepository(PortalContext context, ILogger<TableRepository<T>> log)
//        {
//            _context = context;
//            _dbSet = _context.Set<T>();
//            _logger = log;
//        }
//        T? GetOneBy(Expression<Func<T, bool>> predicate);

//        // 2. الدالة المطلوبة للبحث بـ (where) مع تضمين علاقات (Includes)
//        T? GetOneBy(Expression<Func<T, bool>> predicate, string[] includes);
//        public List<T> GetAll()
//        {
//            try
//            {
//                return _dbSet.Where(d=>d.CurrentState==1).ToList();
//            }
//            catch (Exception ex)
//            {
//                throw new DataAccessException(ex, "", _logger);
//            }
//        }

//        public T GetById(Guid id)
//        {
//            try
//            {
//                return _dbSet.FirstOrDefault(n=>n.Id == id);
//            }
//            catch (Exception ex)
//            {
//                throw new DataAccessException(ex, "", _logger);
//            }
//        }

//        public bool Add(T entity)
//        {
//            try
//            {
//                entity.CreatedDate = DateTime.Now;
//                _dbSet.Add(entity);
//                _context.SaveChanges();
//                return true;

//            }
//            catch (Exception ex)
//            {
//                throw new Exception($"Database error in {typeof(T).Name}: {ex.InnerException?.Message ?? ex.Message}", ex);
//            }
//        }

//        public T AddAndReturn(T entity)
//        {
//            try
//            {
//                entity.CreatedDate = DateTime.Now;
//                _dbSet.Add(entity);
//                _context.SaveChanges();
//                return entity; // 👈 بيرجع الكيان بعد ما يتسجل فعلاً (بـ Id جديد)
//            }
//            catch (Exception ex)
//            {
//                throw new Exception($"Database error in {typeof(T).Name}: {ex.InnerException?.Message ?? ex.Message}", ex);
//            }
//        }


//        public bool Update(T entity)
//        {
//            try
//            {
//                var dbData = GetById(entity.Id);
//                entity.CreatedDate = dbData.CreatedDate;
//                entity.CreatedBy = dbData.CreatedBy;
//                entity.UpdatedDate = DateTime.Now;
//                _context.Entry(entity).State = EntityState.Modified;
//                _context.SaveChanges();
//                return true;
//            }
//            catch (Exception ex)
//            {
//                throw new DataAccessException(ex, "", _logger);
//            }
//        }

//        public bool Delete(Guid id)
//        {
//            try
//            {
//                var entity = GetById(id);
//                if (entity != null)
//                {
//                    _dbSet.Remove(entity);
//                    _context.SaveChanges();
//                    return true;
//                }
//                return false;
//            }
//            catch (Exception ex)
//            {
//                throw new DataAccessException(ex, "", _logger);
//            }
//        }


//        public bool Delete(T entity)
//        {
//            try
//            {
//                _context.Set<T>().Remove(entity);
//                _context.SaveChanges();
//                return true;
//            }
//            catch (Exception ex)
//            {
//                throw new Exception($"Database error while deleting {typeof(T).Name}: {ex.InnerException?.Message ?? ex.Message}", ex);
//            }
//        }


//        public bool ChangeStatus(Guid id,Guid userId, int status =0)
//        {
//            try
//            {
//                var entity = GetById(id);
//                if (entity != null)
//                {
//                    entity.CurrentState = status;
//                    entity.UpdatedBy = userId;
//                    entity.UpdatedDate = DateTime.Now;
//                    _context.Entry(entity).State = EntityState.Modified;
//                    _context.SaveChanges();
//                    return true;
//                }
//                return false;
//            }
//            catch (Exception ex)
//            {
//                throw new DataAccessException(ex, "", _logger);
//            }
//        }
//    }
//}
#endregion



using DAL.Contracts;
using DAL.DbContext;
using DAL.Exceptions;
using Domains;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Repositories
{
    public class TableRepository<T> : ITableRepository<T> where T : BaseTable
    {
        private readonly PortalContext _context;
        private readonly DbSet<T> _dbSet;
        private readonly ILogger<TableRepository<T>> _logger;

        public TableRepository(PortalContext context, ILogger<TableRepository<T>> log)
        {
            _context = context;
            _dbSet = _context.Set<T>();
            _logger = log;
        }

        // =========================================================================
        // الدوال المضافة: تنفيذ GetOneBy
        // =========================================================================

        /// <summary>
        /// Retrieves a single entity based on a specific predicate (where clause).
        /// </summary>
        public T? GetOneBy(Expression<Func<T, bool>> predicate)
        {
            try
            {
                // تطبيق الشرط والبحث عن العنصر الأول أو الافتراضي (null)
                return _dbSet.FirstOrDefault(predicate);
            }
            catch (Exception ex)
            {
                if (_logger == null) throw new Exception("Data Access Error: Logger failed to initialize.", ex);
                throw new DataAccessException(ex, "Error fetching entity with predicate.", _logger);
            }
        }

        /// <summary>
        /// Retrieves a single entity based on a predicate, with support for eager loading (Includes).
        /// </summary>
        public T? GetOneBy(Expression<Func<T, bool>> predicate, string[] includes)
        {
            try
            {
                IQueryable<T> query = _dbSet;

                // تطبيق الـ Includes (Eager Loading)
                if (includes != null)
                {
                    foreach (var include in includes)
                    {
                        query = query.Include(include);
                    }
                }

                // تطبيق الشرط والبحث عن العنصر الأول أو الافتراضي (null)
                return query.FirstOrDefault(predicate);
            }
            catch (Exception ex)
            {
                if (_logger == null) throw new Exception("Data Access Error: Logger failed to initialize.", ex);
                throw new DataAccessException(ex, "Error fetching entity with includes and predicate.", _logger);
            }
        }

        // =========================================================================
        // الدوال الأصلية
        // =========================================================================

        public List<T> GetAll()
        {
            try
            {
                return _dbSet.Where(d => d.CurrentState == 1).ToList();
            }
            catch (Exception ex)
            {
                if (_logger == null) throw new Exception("Data Access Error: Logger failed to initialize.", ex);
                throw new DataAccessException(ex, "", _logger);
            }
        }

        public T? GetById(Guid id)
        {
            try
            {
                return _dbSet.FirstOrDefault(n => n.Id == id);
            }
            catch (Exception ex)
            {
                if (_logger == null) throw new Exception("Data Access Error: Logger failed to initialize.", ex);
                throw new DataAccessException(ex, "", _logger);
            }
        }

        //public bool Add(T entity)
        //{
        //    try
        //    {
        //        entity.CreatedDate = DateTime.Now;
        //        _dbSet.Add(entity);
        //        _context.SaveChanges();
        //        return true;

        //    }
        //    catch (Exception ex)
        //    {
        //        throw new Exception($"Database error in {typeof(T).Name}: {ex.InnerException?.Message ?? ex.Message}", ex);
        //    }
        //}


        public bool Add(T entity)
        {
            try
            {
                entity.CreatedDate = DateTime.Now;
                _dbSet.Add(entity);
                _context.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                var fullError = new StringBuilder();
                fullError.AppendLine("❌ DATABASE ERROR");
                fullError.AppendLine($"Exception: {ex.Message}");
                if (ex.InnerException != null)
                    fullError.AppendLine($"💥 Inner Exception: {ex.InnerException.Message}");
                if (ex.InnerException?.InnerException != null)
                    fullError.AppendLine($"💥 Inner Inner Exception: {ex.InnerException.InnerException.Message}");

                // ✅ Save to a log file temporarily
                File.AppendAllText("C:\\temp\\db_error_log.txt", fullError.ToString() + "\n----------------------\n");

                // also print to Output window
                System.Diagnostics.Debug.WriteLine(fullError.ToString());

                throw;
            }
        }


        public T AddAndReturn(T entity)
        {
            try
            {
                entity.CreatedDate = DateTime.Now;
                _dbSet.Add(entity);
                _context.SaveChanges();
                return entity; // 👈 بيرجع الكيان بعد ما يتسجل فعلاً (بـ Id جديد)
            }
            catch (Exception ex)
            {
                throw new Exception($"Database error in {typeof(T).Name}: {ex.InnerException?.Message ?? ex.Message}", ex);
            }
        }


        public bool Update(T entity)
        {
            try
            {
                var dbData = GetById(entity.Id);
                if(dbData!=null)
                    _context.Entry(dbData).State = EntityState.Detached;

                entity.CreatedDate = dbData.CreatedDate;
                entity.CreatedBy = dbData.CreatedBy;
                entity.UpdatedDate = DateTime.Now;
                entity.CurrentState = 1;
                _context.Entry(entity).State = EntityState.Modified;
                _context.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                if (_logger == null) throw new Exception("Data Access Error: Logger failed to initialize.", ex);
                throw new DataAccessException(ex, "", _logger);
            }
        }

        public bool Delete(Guid id)
        {
            try
            {
                var entity = GetById(id);
                if (entity != null)
                {
                    _dbSet.Remove(entity);
                    _context.SaveChanges();
                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                if (_logger == null) throw new Exception("Data Access Error: Logger failed to initialize.", ex);
                throw new DataAccessException(ex, "", _logger);
            }
        }


        public bool Delete(T entity)
        {
            try
            {
                _context.Set<T>().Remove(entity);
                _context.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception($"Database error while deleting {typeof(T).Name}: {ex.InnerException?.Message ?? ex.Message}", ex);
            }
        }


        public bool ChangeStatus(Guid id, Guid userId, int status = 0)
        {
            try
            {
                var entity = GetById(id);
                if (entity != null)
                {
                    entity.CurrentState = status;
                    entity.UpdatedBy = userId;
                    entity.UpdatedDate = DateTime.Now;
                    _context.Entry(entity).State = EntityState.Modified;
                    _context.SaveChanges();
                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                if (_logger == null) throw new Exception("Data Access Error: Logger failed to initialize.", ex);
                throw new DataAccessException(ex, "", _logger);
            }
        }
        public IQueryable<T> GetFilteredQueryable(Expression<Func<T, bool>>? predicate = null)
        {
            IQueryable<T> query = _dbSet;

            if (predicate != null)
            {
                query = query.Where(predicate);
            }

            // هنا نقوم بإرجاع الـ Queryable ليتم تطبيق الفرز والـ Pagination عليه في طبقة الـ Service
            return query;
        }
        public List<Guid> GetGuidsBy(Expression<Func<T, bool>> predicate, Expression<Func<T, Guid>> selectPredicate)
        {
            try
            {
                // Selects only the Guid property after filtering by the predicate
                return _dbSet.Where(predicate).Select(selectPredicate).ToList();
            }
            catch (Exception ex)
            {
                if (_logger == null) throw new Exception("Data Access Error: Logger failed to initialize.", ex);
                throw new DataAccessException(ex, "", _logger);
            }
        }
    }
}
