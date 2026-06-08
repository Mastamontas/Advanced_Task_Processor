using Domain.Entities;

namespace Domain.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        IRepository<T> Repository<T>() where T : BaseEntity;

        //this returns a int as a value of rows altered, but could be void. Int is useful for debug
        Task<int> SaveAsync();
    }
}
