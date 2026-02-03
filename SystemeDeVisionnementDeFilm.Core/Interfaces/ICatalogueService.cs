using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SystemeDeVisionnementDeFilm.Core.Entities;

namespace SystemeDeVisionnementDeFilm.Core.Interfaces
{
    public interface ICatalogueService 
    {
        Task<IReadOnlyList<Film>> ObtenirCatalogueAsync();
        Task<IReadOnlyList<Film>> RechercherAsync(string terme);
        Task<Film> ObtenirDetailsAsync(int id);
       
    }
}
