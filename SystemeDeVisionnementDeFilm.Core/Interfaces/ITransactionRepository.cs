using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SystemeDeVisionnementDeFilm.Core.Entities;
using SystemeDeVisionnementDeFilm.SharedKernel.Interfaces;

namespace SystemeDeVisionnementDeFilm.Core.Interfaces
{
    public interface ITransactionRepository : IRepository<Transaction>, IAsyncRepository<Transaction>
    {
        Task<Transaction> GetByIdWithSessionAsync(int id);
        Task<Transaction?> GetByIdAsync(int id);




        IReadOnlyList<Transaction> ListByMembreId(int membreId);
        Task<IReadOnlyList<Transaction>> ListByMembreIdAsync(int membreId);
    }

}
