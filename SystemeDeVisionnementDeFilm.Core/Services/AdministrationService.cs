using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SystemeDeVisionnementDeFilm.Core.Entities;
using SystemeDeVisionnementDeFilm.Core.Interfaces;

namespace SystemeDeVisionnementDeFilm.Core.Services
{
    public class AdministrationService : IAdministrationService
    {
        private readonly IFilmRepository _filmRepository;
        private readonly IUtilisateurRepository _utilisateurRepository;

        public AdministrationService(IFilmRepository filmRepository, IUtilisateurRepository utilisateurRepository)
        {
            _filmRepository = filmRepository;
            _utilisateurRepository = utilisateurRepository;
        }

        public async Task AjouterFilm(Film film)
        {
            await _filmRepository.AddAsync(film);
        }

        public async Task<IReadOnlyList<Film>> ListerFilmsAsync(int item, int nbItem)
        {
            var all = await _filmRepository.ListAllAsync();
            return all.Skip(item).Take(nbItem).ToList();
        }

        public async Task<IReadOnlyList<Film>> ListerFilmsAsync()
        {
            return await _filmRepository.ListAllAsync();
        }

        public async Task ModifierFilm(Film film)
        {
            await _filmRepository.UpdateAsync(film);
        }

        public async Task SupprimerFilm(Film film)
        {
            await _filmRepository.DeleteAsync(film);
        }

        public int ModifierInfos(Administrateur administrateur)
        {
            throw new NotImplementedException();
        }

        public IReadOnlyList<Film> ListerFilms(int item, int nbItem)
        {
            return _filmRepository.ListAllAsync().GetAwaiter().GetResult().Skip(item).Take(nbItem).ToList();
        }

        public async Task ModifierMembre(Membre membre)
        {
            
            await _utilisateurRepository.UpdateAsync(membre);
        }
    }
}