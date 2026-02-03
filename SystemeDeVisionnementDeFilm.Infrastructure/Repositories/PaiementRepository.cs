using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SystemeDeVisionnementDeFilm.Core.Entities;
using Microsoft.EntityFrameworkCore;                 
using SystemeDeVisionnementDeFilm.Core.Interfaces;

namespace SystemeDeVisionnementDeFilm.Infrastructure.Repositories
{
    public class PaiementRepository : EfRepository<Paiement>, IPaiementRepository
    {
        public PaiementRepository(SystemeDeVisionnementDeFilmContext systemeDeVisionnementDeFilmContext) : base(systemeDeVisionnementDeFilmContext)
        {
        }

        public Paiement GetByIdCarteCredit(int id)
        {
            throw new NotImplementedException();
        }

        public Task<Paiement> GetByIdWithCarteCreditAsync(int id)
        {
            throw new NotImplementedException();
        }

        public Paiement GetByIdWithCompte(int id)
        {
            throw new NotImplementedException();
        }

        public Task<Paiement> GetByIdWithCompteAsync(int id)
        {
            throw new NotImplementedException();
        }
    }
}
