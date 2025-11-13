using System.Threading.Tasks;

namespace FitnessCenter.Infrastructure.Repositories
{
    public interface IUnitOfWork
    {
        IRepository<T> Repository<T>() where T : class;
        Task<int> SaveChangesAsync();
    }
}
