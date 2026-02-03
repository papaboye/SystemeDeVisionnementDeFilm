using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SystemeDeVisionnementDeFilm.Core.Entities;
using SystemeDeVisionnementDeFilm.SharedKernel.Interfaces;

namespace SystemeDeVisionnementDeFilm.Core.Interfaces
{
    public interface ICompteRepository : IAsyncRepository<Compte>, IRepository<Compte>
    {
        Task<Compte> GetByIdWithMembre(int id);
       
        Task<Compte> GetByIdWithCarteCreditAsync(int id);
        
    }
}
