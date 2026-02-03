using System.Collections.Generic;
using System.Threading.Tasks;
using SystemeDeVisionnementDeFilm.SharedKernel;

namespace SystemeDeVisionnementDeFilm.SharedKernel.Interfaces
{
    public interface IAsyncRepository<T> where T : BaseEntity, IAggregateRoot
    {
        Task<T> GetByIdAsync(int id);
        Task UpdateAsync(T entity);
        
        Task<IReadOnlyList<T>> ListAllAsync();
        IReadOnlyList<T> ListAll();
        Task<IReadOnlyList<T>> ListAsync(ISpecification<T> spec);
        IReadOnlyList<T> List(ISpecification<T> spec);
        Task<T> AddAsync(T entity);
        //void UpdateAsync(T entity);
        void UpdateEntity(T entity); // Added for bug "already attached"
        Task SaveAsync();
       
        Task DeleteAsync(T entity);
        Task<int> CountAsync(ISpecification<T> spec);
    }
}
