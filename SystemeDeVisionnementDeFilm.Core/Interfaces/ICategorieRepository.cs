using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SystemeDeVisionnementDeFilm.Core.Entities;
using SystemeDeVisionnementDeFilm.SharedKernel.Interfaces;

namespace SystemeDeVisionnementDeFilm.Core.Interfaces
{
    public interface ICategorieRepository : IAsyncRepository<Categorie>, IRepository<Categorie>
    {
        Task<Categorie> GetByIdWithFilmAsync(int  id);
        Categorie GetByIdWithFilms(int id);
        Task<Categorie> GetByIdWithMembreAsync(int id);
        Categorie GetByIdWithMembres(int id);
    }
}
