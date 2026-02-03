using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SystemeDeVisionnementDeFilm.Core.Entities;
using SystemeDeVisionnementDeFilm.Core.Interfaces;

namespace SystemeDeVisionnementDeFilm.Core.Services
{
    public class SessionService : ISessionService
    {
        private readonly IUtilisateurRepository _utilisateurRepository;

        public SessionService(IUtilisateurRepository utilisateurRepository)
        {
            _utilisateurRepository = utilisateurRepository;
        }

        public async Task<Utilisateur> ValiderConnexionAsync(string identifiant, string motdepasse)
        {
            
            var users = await _utilisateurRepository.ListAllAsync();
            var user = users.FirstOrDefault(u => u.nomUsager == identifiant && u.motDePasse == motdepasse);
            return user; 
        }

        public async Task<Membre> ConfirmerFormulaireInscriptionMembreAsync(Membre membre)
        {
            await _utilisateurRepository.AddAsync(membre);
            return membre;
        }

        public async Task<Administrateur> ConfirmerFormulaireInscriptionAdministrateurAsyn(Administrateur administrateur)
        {
            await _utilisateurRepository.AddAsync(administrateur);
            return administrateur;
        }

        public Task<TxVisionnement> VisionnerFilmAsync(Film film) => throw new NotImplementedException();
        public Task<DataStream> VisualiserDatastreamingAsync(DataStream dataStream) => throw new NotImplementedException();
    }
}