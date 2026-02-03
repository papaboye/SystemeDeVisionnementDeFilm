using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SystemeDeVisionnementDeFilm.Core.Entities;

namespace SystemeDeVisionnementDeFilm.Core.Interfaces
{
    public interface IAdministrationService
    {
        Task AjouterFilm(Film film);
        

       Task ModifierFilm(Film film);
        
        
        Task SupprimerFilm(Film film);
       
        Task<IReadOnlyList<Film>> ListerFilmsAsync(int item, int nbItem);
        IReadOnlyList<Film> ListerFilms(int item, int nbItem);
       // Task<Administrateur> ModifierInfosAsync(Administrateur administrateur);
        int ModifierInfos(Administrateur administrateur);
        Task ModifierMembre(Membre membre);
        Task<IReadOnlyList<Film>> ListerFilmsAsync();

    }
}
