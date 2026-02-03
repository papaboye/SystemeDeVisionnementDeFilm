using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SystemeDeVisionnementDeFilm.Core.Entities;
using SystemeDeVisionnementDeFilm.SharedKernel.Interfaces;

namespace SystemeDeVisionnementDeFilm.Core.Interfaces
{
    public interface IPaiementRepository : IAsyncRepository<Paiement>, IRepository<Paiement>
    {
        Task<Paiement> GetByIdWithCompteAsync(int id);
        Paiement GetByIdWithCompte(int id);
        Task<Paiement> GetByIdWithCarteCreditAsync(int id);
        Paiement GetByIdCarteCredit(int id);

    }
}
