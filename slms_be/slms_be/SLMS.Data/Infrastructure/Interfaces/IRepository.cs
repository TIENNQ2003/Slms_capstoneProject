using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using SLMS.Data.Core;

namespace SLMS.Data.Infrastructure.Interfaces
{
    public interface IRepository<T>
    {
        #region Methods
        void Insert(T entity);
        void Remove(IEnumerable<T> entities);
        void Attach(T entity);
        void Remove(T entity);
        void Insert(IEnumerable<T> IsEntity);
        void Update(T entityToUpdate);
        void Update(IEnumerable<T> entityToUpdate);
        Task<bool> CheckExist(Expression<Func<T, bool>> predicate, Ref<CheckError> checkError = null);
        Task<int> GetCount(Expression<Func<T, bool>> predicate, Ref<CheckError> checkError = null);
        Task<T> GetById(object id, Ref<CheckError> checkError = null);
        Task<IEnumerable<T>> Get(string storedProcedureName, SqlParameter[] parameters = null, Ref<CheckError> checkError = null);
        Task<T> GetOne(string storedProcedureName, SqlParameter[] parameters = null, Ref<CheckError> checkError = null);
        IEnumerable<SqlParameter> GetOutPut(string storedProcedureName, SqlParameter[] parameters = null, Ref<CheckError> checkError = null);
        IQueryable<T> FindAll(Expression<Func<T, bool>> predicate, params Expression<Func<T, Object>>[] includeProperties);
        Task<bool> Delete(Object id, Ref<CheckError> checkError = null);
        Task<bool> Delete(T entity, Ref<CheckError> checkError = null);
        Task<bool> DeleteAll(IList<T> list, Ref<CheckError> checkError = null);
        IQueryable<T> GetQueryable();
        IQueryable<T> GetQueryable(Expression<Func<T, bool>> condition);
        #endregion
    }
}
