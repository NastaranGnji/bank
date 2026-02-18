
using Microsoft.EntityFrameworkCore;
using SimpleBank.DataLayer;
using System.Linq.Expressions;


namespace SimpleBank.Service.Services
{
    public interface IRepository<T> where T : DataAccessBaseEntity
    {
        DbSet<T> Entities { get; }


        #region Sync
        bool Any(Expression<Func<T, bool>> predicate);
        List<T> GetAllAsNoTracking { get; }
        IQueryable<T> Query();
        List<T> GetAll();
        List<T> GetAllRemoved();

        T GetById(long id);

        void Add(T entity, bool SaveNow = true);
        void AddRange(List<T> entities, bool SaveNow = true);

        void Update(T entity, bool SaveNow = true);
        void UpdateRange(List<T> entities, bool SaveNow = true);

        void Remove(T entity, bool SaveNow = true);
        void RemoveById(long id, bool SaveNow = true);

        void RemoveRange(List<T> entities, bool SaveNow = true);
        void RemoveRangeById(List<long> AllId, bool SaveNow = true);

        void DeleteForever(T entity, bool SaveNow = true);
        void DeleteForeverById(long id, bool SaveNow = true);

        void DeleteForeverRange(List<T> entities, bool SaveNow = true);
        void DeleteForeverRangeById(List<long> AllId, bool SaveNow = true);

        void SaveChanges();

        #endregion

        #region Async
         
        Task<List<T>> GetAllAsNoTrackingAsync { get; }

        Task<List<T>> GetAllAsync();
        Task<List<T>> GetAllRemovedAsync();

        Task<T> GetByIdAsync(long id);

        Task AddAsync(T entity, bool SaveNow = true);
        Task AddRangeAsync(List<T> entities, bool SaveNow = true);

        Task UpdateAsync(T entity, bool SaveNow = true);
        Task UpdateRangeAsync(List<T> entities, bool SaveNow = true);

        Task RemoveAsync(T entity, bool SaveNow = true);
        Task RemoveByIdAsync(long id, bool SaveNow = true);

        Task RemoveRangeAsync(List<T> entities, bool SaveNow = true);
        Task RemoveRangeByIdAsync(List<long> AllId, bool SaveNow = true);

        Task DeleteForeverAsync(T entity, bool SaveNow = true);
        Task DeleteForeverByIdAsync(long id, bool SaveNow = true);

        Task DeleteForeverRangeAsync(List<T> entities, bool SaveNow = true);
        Task DeleteForeverRangeByIdAsync(List<long> AllId, bool SaveNow = true);

        Task SaveChangesAsync();
        #endregion
    }
}
