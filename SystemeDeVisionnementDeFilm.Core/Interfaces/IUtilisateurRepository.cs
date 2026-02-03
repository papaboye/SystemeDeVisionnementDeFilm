using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SystemeDeVisionnementDeFilm.Core.Entities;
using SystemeDeVisionnementDeFilm.SharedKernel.Interfaces;

namespace SystemeDeVisionnementDeFilm.Core.Interfaces
{
    public interface IUtilisateurRepository : IRepository<Utilisateur>, IAsyncRepository<Utilisateur>
    {
        Task <Utilisateur> GetByNomUsagerAsync(string nomusager);
       
        Task<Membre> GetByMembreAsync(int membreId);
        Task<IReadOnlyList<Membre>> ListMembresAsync();
        Task<Membre?> GetMembreByIdWithCompteAsync(int id);
        //Task<Administrateur> GetByAdministrateurAsync(int AdministrateurId);
    }
}
