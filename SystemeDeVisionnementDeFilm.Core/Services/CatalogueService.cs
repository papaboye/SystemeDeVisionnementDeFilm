using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using SystemeDeVisionnementDeFilm.Core.Entities;
using SystemeDeVisionnementDeFilm.Core.Interfaces;

namespace SystemeDeVisionnementDeFilm.Core.Services
{
    public class CatalogueService : ICatalogueService
    {
        private readonly IFilmRepository _filmRepository;

        public CatalogueService(IFilmRepository filmRepository)
        {
            _filmRepository = filmRepository ?? throw new ArgumentNullException(nameof(filmRepository));
        }

        public async Task<IReadOnlyList<Film>> ObtenirCatalogueAsync()
        {
            return await _filmRepository.ListAllAsync();
        }

        public async Task<Film> ObtenirDetailsAsync(int id)
        {
            
            if (id <= 0) return null;
            if (_filmRepository.GetByIdWithCategorieAsync != null)
                return await _filmRepository.GetByIdWithCategorieAsync(id);
            return await _filmRepository.GetByIdAsync(id);
        }

        public async Task<IReadOnlyList<Film>> RechercherAsync(string terme)
        {
            if (string.IsNullOrWhiteSpace(terme))
                return Array.Empty<Film>();

            
            return await _filmRepository.SearchAsync(terme.Trim());
        }
    }
}