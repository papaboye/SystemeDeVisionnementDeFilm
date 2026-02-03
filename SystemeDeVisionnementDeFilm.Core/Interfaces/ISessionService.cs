using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SystemeDeVisionnementDeFilm.Core.Entities;
namespace SystemeDeVisionnementDeFilm.Core.Interfaces
{
    public interface ISessionService 
    {

      
        
      

        Task<Membre> ConfirmerFormulaireInscriptionMembreAsync(Membre membre);
       
        Task<Administrateur> ConfirmerFormulaireInscriptionAdministrateurAsyn(Administrateur administrateur);
       

        Task <Utilisateur>ValiderConnexionAsync(string identifiant, string motdepasse);
        
        
        
        Task<TxVisionnement> VisionnerFilmAsync(Film film);
        
        Task<DataStream> VisualiserDatastreamingAsync(DataStream dataStream);
       
        
        
        
        
    }
}

