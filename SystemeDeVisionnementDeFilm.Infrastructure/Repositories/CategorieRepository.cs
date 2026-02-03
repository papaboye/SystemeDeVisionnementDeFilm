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
    public class CategorieRepository : EfRepository<Categorie>, ICategorieRepository
    {
        public CategorieRepository(SystemeDeVisionnementDeFilmContext systemeDeVisionnementDeFilmContext) : base(systemeDeVisionnementDeFilmContext)
        {
        }
        public  Task<Categorie> GetByIdWithFilmAsync(int id)
        {
            return  _systemeDeVisionnementDeFilmContext.Categories
                .Include(c => c.Film)
                .FirstOrDefaultAsync(c => c.Id == id);
            throw new NotImplementedException();
        } 

        public Categorie GetByIdWithFilms(int id)
        {
            return _systemeDeVisionnementDeFilmContext.Categories
               .Include(c => c.Film)
                .FirstOrDefault(c => c.Id == id);
            throw new NotImplementedException();
        }
        public  Task<Categorie> GetByIdWithMembreAsync(int id)
        {
            return  _systemeDeVisionnementDeFilmContext.Categories
                .Include(c => c.Membre)
                .FirstOrDefaultAsync(  c => c.Id == id);
        }
        public Categorie GetByIdWithMembres(int id)
        {
            return _systemeDeVisionnementDeFilmContext.Categories
        .Include(c => c.Membre)
        .FirstOrDefault(c => c.Id == id);
            throw new NotImplementedException();
        }
    }
}
