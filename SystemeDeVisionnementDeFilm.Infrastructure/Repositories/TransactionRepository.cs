using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using SystemeDeVisionnementDeFilm.Core.Entities;
using SystemeDeVisionnementDeFilm.Core.Interfaces;

namespace SystemeDeVisionnementDeFilm.Infrastructure.Repositories
{
    public class TransactionRepository : EfRepository<Transaction>, ITransactionRepository
    {
        public TransactionRepository(SystemeDeVisionnementDeFilmContext systemeDeVisionnementDeFilmContext) : base(systemeDeVisionnementDeFilmContext)
        {
        }

        public Task<Abonnement> GetAbonnementActifAsync(int membreId)
        {
            throw new NotImplementedException();
        }

        public  Task<Transaction> GetByIdWithSessionAsync(int id)
        {
            return  _systemeDeVisionnementDeFilmContext.Set<Transaction>()
            .Include(t => t.Session) 
            .FirstOrDefaultAsync(t => t.Id == id);
           
        }

        public Transaction GetByIdWithSessions(int id)
        {
            throw new NotImplementedException();
        }



        public IReadOnlyList<Transaction> ListByMembreId(int membreId)
        {
            return _systemeDeVisionnementDeFilmContext.Set<Transaction>()
                .Where(t => t.MembreId == membreId)
                .OrderByDescending(t => t.Date)
                .ToList();
        }

        public async Task<IReadOnlyList<Transaction>> ListByMembreIdAsync(int membreId)
        {
            return await _systemeDeVisionnementDeFilmContext.Set<Transaction>()
        .Where(t => t.MembreId == membreId)
        .OrderByDescending(t => t.Date)
        .ToListAsync();
            
        }
    }
}
