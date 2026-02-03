using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SystemeDeVisionnementDeFilm.Core.Entities;
using SystemeDeVisionnementDeFilm.SharedKernel.Interfaces;

namespace SystemeDeVisionnementDeFilm.Core.Interfaces
{
    public interface IFilmRepository : IAsyncRepository<Film>, IRepository<Film>
    {
        
        Task<Film> GetByIdWithCategorieAsync(int id);
       
        Task<Film> GetByIdWithBandeAnnonceAsync(int id);
        Task<IReadOnlyList<Film>> SearchAsync(string terme);

    }
}
