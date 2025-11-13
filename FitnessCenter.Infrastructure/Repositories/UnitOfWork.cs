using System;
using System.Collections.Concurrent;
using System.Threading.Tasks;
using FitnessCenter.Infrastructure.Data;

namespace FitnessCenter.Infrastructure.Repositories
{
    public class UnitOfWork : IUnitOfWork, IDisposable
    {
        private readonly ApplicationDbContext _db;
        private readonly ConcurrentDictionary<Type, object> _repos = new();

        public UnitOfWork(ApplicationDbContext db)
        {
            _db = db;
        }

        public IRepository<T> Repository<T>() where T : class
        {
            var t = typeof(T);
            if (!_repos.ContainsKey(t))
            {
                var repo = new EfRepository<T>(_db);
                _repos[t] = repo;
            }

            return (IRepository<T>)_repos[t]!;
        }

        public async Task<int> SaveChangesAsync()
        {
            return await _db.SaveChangesAsync();
        }

        public void Dispose()
        {
            _db.Dispose();
        }
    }
}
