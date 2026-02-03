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
    public class UtilisateurRepository : EfRepository<Utilisateur>, IUtilisateurRepository
    {
        public UtilisateurRepository(SystemeDeVisionnementDeFilmContext systemeDeVisionnementDeFilmContext) : base(systemeDeVisionnementDeFilmContext)
        {
        }

        public async Task<Administrateur?> GetByAdministrateurAsync(int administrateurId)
        {
            return await _systemeDeVisionnementDeFilmContext.Set<Utilisateur>()
                .OfType<Administrateur>()
                .FirstOrDefaultAsync(a => a.Id == administrateurId);
        }

        public async Task<Membre?> GetByMembreAsync(int membreId)
        {
            return await _systemeDeVisionnementDeFilmContext.Set<Utilisateur>()
                .OfType<Membre>()
                .FirstOrDefaultAsync(m => m.Id == membreId);
        }

        public  Task<Utilisateur> GetByNomUsagerAsync(string nomusager)
        {
            return  _systemeDeVisionnementDeFilmContext.Set<Utilisateur>()
                .FirstOrDefaultAsync(u=>u.nomUsager == nomusager);
            
        }

        public Task<Membre> GetMembreByIdWithCompteAsync(int id)
        {
            return _systemeDeVisionnementDeFilmContext.Set<Membre>()
        .Include(m => m.Compte)
        .FirstOrDefaultAsync(m => m.Id == id);
        }

        public async Task<IReadOnlyList<Membre>> ListMembresAsync()
        {
            return await _systemeDeVisionnementDeFilmContext
        .Set<Membre>()
        .ToListAsync();

        }
    }
}
