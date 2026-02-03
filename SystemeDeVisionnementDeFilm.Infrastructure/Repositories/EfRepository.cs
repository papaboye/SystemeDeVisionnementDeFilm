using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using SystemeDeVisionnementDeFilm.SharedKernel;
using SystemeDeVisionnementDeFilm.Infrastructure;
using SystemeDeVisionnementDeFilm.SharedKernel.Interfaces;

namespace SystemeDeVisionnementDeFilm.Infrastructure.Repositories
{
    public class EfRepository<T> : IAsyncRepository<T>, IRepository<T> where T : BaseEntity, IAggregateRoot
    {
        protected readonly SystemeDeVisionnementDeFilmContext _systemeDeVisionnementDeFilmContext;

        public EfRepository(SystemeDeVisionnementDeFilmContext systemeDeVisionnementDeFilmContext)
        {
            _systemeDeVisionnementDeFilmContext = systemeDeVisionnementDeFilmContext;
        }
        public async Task<T> GetByIdAsync(int id)
        {
            return await
                _systemeDeVisionnementDeFilmContext.Set<T>().FindAsync(id);
        }
        public async Task<IReadOnlyList<T>> ListAllAsync() {
            return await
                _systemeDeVisionnementDeFilmContext.Set<T>().ToListAsync();
        }
        public async Task<IReadOnlyList<T>> ListAsync(ISpecification<T> spec)
        {
            return await ApplySpecification(spec).ToListAsync();
        }
        
        public async Task<T> AddAsync(T entity)
        {
            await _systemeDeVisionnementDeFilmContext.Set<T>().AddAsync(entity);
            await _systemeDeVisionnementDeFilmContext.SaveChangesAsync();
            return entity;

        }
       
        public async Task UpdateAsync(T entity)
        {
            _systemeDeVisionnementDeFilmContext.Entry(entity).State = EntityState.Modified;
            await _systemeDeVisionnementDeFilmContext.SaveChangesAsync();
        }
        public async Task DeleteAsync(T entity)
        {
            _systemeDeVisionnementDeFilmContext.Set<T>().Remove(entity);
            await _systemeDeVisionnementDeFilmContext.SaveChangesAsync();
        }
        public T Add(T entity)
        {
            _systemeDeVisionnementDeFilmContext.Set<T>().Add(entity);
            _systemeDeVisionnementDeFilmContext.SaveChanges();
            return entity;

        }

         public int Update(T entity)
        {
            _systemeDeVisionnementDeFilmContext.Entry(entity).State = EntityState.Modified;
            return _systemeDeVisionnementDeFilmContext.SaveChanges();
        }

        

        public int Delete(T entity)
        {
            _systemeDeVisionnementDeFilmContext.Set<T>().Remove(entity);
            return _systemeDeVisionnementDeFilmContext.SaveChanges();
        }

        public T GetById(int id)
        {
            return _systemeDeVisionnementDeFilmContext.Set<T>().Find(id);
            throw new NotImplementedException();
        }
        
         private IQueryable<T> ApplySpecification(ISpecification<T> spec)
        {
            return SpecificationEvaluator<T>.GetQuery(_systemeDeVisionnementDeFilmContext.Set<T>().AsQueryable(), spec);
        }
        

        public async Task<int> CountAsync(ISpecification<T> spec)
        {
            return await ApplySpecification(spec).CountAsync();
        }


        public IReadOnlyList<T> ListAll()
        {
            return _systemeDeVisionnementDeFilmContext.Set<T>().ToList();
            throw new NotImplementedException();
        }

        

        public IReadOnlyList<T> List(ISpecification<T> spec)
        {
            throw new NotImplementedException();
        }

        

        public bool EntityExists(int id)
        {
            throw new NotImplementedException();
        }
       



        T1 IRepository<T>.GetById<T1>(int id)
        {
            throw new NotImplementedException();
        }

        List<T1> IRepository<T>.List<T1>()
        {
            throw new NotImplementedException();
        }

        T1 IRepository<T>.Add<T1>(T1 entity)
        {
            throw new NotImplementedException();
        }

        void IRepository<T>.Update<T1>(T1 entity)
        {
            throw new NotImplementedException();
        }

        void IRepository<T>.Delete<T1>(T1 entity)
        {
            throw new NotImplementedException();
        }

        public void UpdateEntity(T entity)
        {
            throw new NotImplementedException();
        }

        public Task SaveAsync()
        {
            throw new NotImplementedException();
        }
    }
}
