using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using SystemeDeVisionnementDeFilm.Core.Entities;
using SystemeDeVisionnementDeFilm.SharedKernel.Interfaces;
using SystemeDeVisionnementDeFilm.Core.Interfaces;

namespace SystemeDeVisionnementDeFilm.Infrastructure.Repositories
{
    public class FilmRepository : EfRepository<Film>, IFilmRepository
    {
        public FilmRepository(SystemeDeVisionnementDeFilmContext systemeDeVisionnementDeFilmContext) : base(systemeDeVisionnementDeFilmContext)
        {
        }

        public Task<Film> GetByIdWithBandeAnnonceAsync(int id)
        {
            return _systemeDeVisionnementDeFilmContext.Films
                .Include(c => c.BandeAnnonces)
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        public Film GetByIdWithBandeAnnoncess(int id)
        {
            return _systemeDeVisionnementDeFilmContext.Films
                .Include(c => c.BandeAnnonces)
                .FirstOrDefault(c => c.Id == id);
        }

        public Film GetByIdWithCategories(int id)
        {
            return _systemeDeVisionnementDeFilmContext.Films
                .Include(f => f.Categorie)
                .FirstOrDefault(c => c.Id == id);
        }

        public Task<Film> GetByIdWithCategorieAsync(int id)
        {
            return _systemeDeVisionnementDeFilmContext.Films
                .Include(f => f.Categorie)
                .FirstOrDefaultAsync(f => f.Id == id);
        }

        public async Task<IReadOnlyList<Film>> SearchAsync(string terme)
        {
            if (string.IsNullOrWhiteSpace(terme))
                return await _systemeDeVisionnementDeFilmContext.Films.ToListAsync();

            terme = terme.Trim();
            return await _systemeDeVisionnementDeFilmContext.Films
                .Where(f =>
                    EF.Functions.Like(f.titre ?? string.Empty, $"%{terme}%") ||
                    EF.Functions.Like(f.motsCles ?? string.Empty, $"%{terme}%") ||
                    EF.Functions.Like(f.synopsis ?? string.Empty, $"%{terme}%"))
                .ToListAsync();
        }
    }
}