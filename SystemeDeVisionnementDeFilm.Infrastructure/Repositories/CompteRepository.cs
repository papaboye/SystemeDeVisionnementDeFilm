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
    public class CompteRepository : EfRepository<Compte>, ICompteRepository
    {
        public CompteRepository(SystemeDeVisionnementDeFilmContext systemeDeVisionnementDeFilmContext) : base(systemeDeVisionnementDeFilmContext)
        {
        }
        public  Task<Compte> GetByIdWithMembreAsync(int id)
        {
            return  _systemeDeVisionnementDeFilmContext // A corriger apres 
                .Set<Compte>()
                .Include(c => c.Membre).FirstOrDefaultAsync(c => c.Id == id);
            throw new NotImplementedException();
        }

       
        public Task<Compte> GetByIdWithMembre(int id)
        {
            throw new NotImplementedException();
        }

        public Compte GetByIdWithCarteCredits(int id)
        {
            throw new NotImplementedException();
        }

        public Task<Compte> GetByIdWithClientAsync(int id)
        {
            throw new NotImplementedException();
        }

        public Compte GetByIdWithClient(int id)
        {
            throw new NotImplementedException();
        }

        public Task<Compte> GetByIdWithCarteCreditAsync(int id)
        {
            throw new NotImplementedException();
        }
    }
}
