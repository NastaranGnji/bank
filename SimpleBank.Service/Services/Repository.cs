

using Microsoft.EntityFrameworkCore;
using SimpleBank.DataLayer;
using SimpleBank.DataLayer.Context;
using System.Linq.Expressions;


namespace SimpleBank.Service.Services
{
	public class Repository<T> : IRepository<T> where T : DataAccessBaseEntity
    {
       
        protected readonly SimpleBankContext _context;
        private readonly DbSet<T> _entity;
        public List<T> GetAllAsNoTracking => _entity.AsNoTracking().ToList();
		public Task<List<T>> GetAllAsNoTrackingAsync => _entity.AsNoTracking().ToListAsync();

		public DbSet<T> Entities { get; }
		public Repository(SimpleBankContext dbContext)
		{
			_context = dbContext;
			_entity = _context.Set<T>();
			Entities = _context.Set<T>();
		}

		public void Add(T entity, bool SaveNow = true)
		{

			_entity.Add(entity);
			if (SaveNow)
				_context.SaveChanges();
		}
        public IQueryable<T> Query()
        {
            return _context.Set<T>();
        }

        public bool Any(Expression<Func<T, bool>> predicate)
        {
            return _entity.Any(predicate);
        }



        public async Task AddAsync(T entity, bool SaveNow = true)
		{
			await _entity.AddAsync(entity);
			if (SaveNow)
				await _context.SaveChangesAsync();
		}

		public void AddRange(List<T> entities, bool SaveNow = true)
		{
			_entity.AddRange(entities);
			if (SaveNow)
				_context.SaveChanges();
		}

		public async Task AddRangeAsync(List<T> entities, bool SaveNow = true)
		{
			await _entity.AddRangeAsync(entities);
			if (SaveNow)
				await _context.SaveChangesAsync();
		}

		public void DeleteForever(T entity, bool SaveNow = true)
		{
			_entity.Remove(entity);
			if (SaveNow)
				_context.SaveChanges();
		}

		public async Task DeleteForeverAsync(T entity, bool SaveNow = true)
		{
			_entity.Remove(entity);
			if (SaveNow)
				await _context.SaveChangesAsync();
		}

		public void DeleteForeverById(long id, bool SaveNow = true)
		{
			var entity = _entity.FirstOrDefault(i => i.Id == id);
			_entity.Remove(entity);
			if (SaveNow)
				_context.SaveChanges();
		}

		public async Task DeleteForeverByIdAsync(long id, bool SaveNow = true)
		{
			var entity = await _entity.FirstOrDefaultAsync(i => i.Id == id);
			_entity.Remove(entity);
			if (SaveNow)
				await _context.SaveChangesAsync();
		}

		public void DeleteForeverRange(List<T> entities, bool SaveNow = true)
		{
			_entity.RemoveRange(entities);
			if (SaveNow)
				_context.SaveChanges();
		}

		public async Task DeleteForeverRangeAsync(List<T> entities, bool SaveNow = true)
		{
			_entity.RemoveRange(entities);
			if (SaveNow)
				await _context.SaveChangesAsync();
		}

		public void DeleteForeverRangeById(List<long> AllId, bool SaveNow = true)
		{
			foreach (var id in AllId)
			{
				var entity = _entity.FirstOrDefault(i => i.Id == id);
				_entity.Remove(entity);
			}
			if (SaveNow)
			{
				_context.SaveChanges();
			}
		}

		public async Task DeleteForeverRangeByIdAsync(List<long> AllId, bool SaveNow = true)
		{
			foreach (var id in AllId)
			{
				var entity = await _entity.FirstOrDefaultAsync(i => i.Id == id);
				_entity.Remove(entity);
			}
			if (SaveNow)
				await _context.SaveChangesAsync();
		}

		public List<T> GetAll()
		{
			return _entity.Where(i => i.IsDelete == false).ToList();

		}

		public async Task<List<T>> GetAllAsync()
		{
			return await _entity.Where(i => i.IsDelete == false).ToListAsync();

		}

		public List<T> GetAllRemoved()
		{
			return _entity.Where(i => i.IsDelete == true).ToList();
		}

		public async Task<List<T>> GetAllRemovedAsync()
		{
			return await _entity.Where(i => i.IsDelete == true).ToListAsync();
		}

		public T GetById(long id)
		{
			return _entity.Where(i => i.IsDelete == false).FirstOrDefault(i => i.Id == id);
		}

		public async Task<T> GetByIdAsync(long id)
		{
			return await _entity.Where(i => i.IsDelete == false).FirstOrDefaultAsync(i => i.Id == id);

		}

		public void Remove(T entity, bool SaveNow = true)
		{
			entity.IsDelete = true;
			_entity.Update(entity);
			if (SaveNow)
				_context.SaveChanges();
		}

		public async Task RemoveAsync(T entity, bool SaveNow = true)
		{

			entity.IsDelete = true;
			_entity.Update(entity);
			if (SaveNow)
				await _context.SaveChangesAsync();
		}

		public void RemoveById(long id, bool SaveNow = true)
		{
			var entity = _entity.FirstOrDefault(i => i.Id == id);
			entity.IsDelete = true;
			_entity.Update(entity);
			if (SaveNow)
				_context.SaveChanges();
		}

		public async Task RemoveByIdAsync(long id, bool SaveNow = true)
		{
			var entity = await _entity.FirstOrDefaultAsync(i => i.Id == id);
			entity.IsDelete = true;
			_entity.Update(entity);
			if (SaveNow)
				await _context.SaveChangesAsync();
		}

		public void RemoveRange(List<T> entities, bool SaveNow = true)
		{
			foreach (var entity in entities)
			{
				entity.IsDelete = true;
				_entity.Update(entity);
			}
			if (SaveNow)
				_context.SaveChanges();
		}

		public async Task RemoveRangeAsync(List<T> entities, bool SaveNow = true)
		{
			foreach (var entity in entities)
			{
				entity.IsDelete = true;
				_entity.Update(entity);
			}
			if (SaveNow)
				await _context.SaveChangesAsync();
		}

		public void RemoveRangeById(List<long> AllId, bool SaveNow = true)
		{
			foreach (var id in AllId)
			{
				var entity = _entity.FirstOrDefault(i => i.Id == id);
				entity.IsDelete = true;
				_entity.Update(entity);
			}
			if (SaveNow)
				_context.SaveChanges();
		}

		public async Task RemoveRangeByIdAsync(List<long> AllId, bool SaveNow = true)
		{
			foreach (var id in AllId)
			{
				var entity = await _entity.FirstOrDefaultAsync(i => i.Id == id);
				entity.IsDelete = true;
				_entity.Update(entity);
			}
			if (SaveNow)
				await _context.SaveChangesAsync();
		}

		public void SaveChanges()
		{
			_context.SaveChanges();
		}

		public async Task SaveChangesAsync()
		{
			await _context.SaveChangesAsync();
		}

		public void Update(T entity, bool SaveNow = true)
		{
			_entity.Update(entity);
			_context.SaveChanges();
		}

		public async Task UpdateAsync(T entity, bool SaveNow = true)
		{
			_entity.Update(entity);
			await _context.SaveChangesAsync();
		}

		public void UpdateRange(List<T> entities, bool SaveNow = true)
		{
			_entity.UpdateRange(entities);
			_context.SaveChanges();
		}

		public async Task UpdateRangeAsync(List<T> entities, bool SaveNow = true)
		{
			_entity.UpdateRange(entities);
			await _context.SaveChangesAsync();
		}
	}
}
