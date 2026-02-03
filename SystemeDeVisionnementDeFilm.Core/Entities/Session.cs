using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SystemeDeVisionnementDeFilm.SharedKernel;
using SystemeDeVisionnementDeFilm.SharedKernel.Interfaces;
using static System.Reflection.Metadata.BlobBuilder;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace SystemeDeVisionnementDeFilm.Core.Entities
{
    public class Session : BaseEntity, IAggregateRoot
    {
        public string numero {  get; set; }
        public DateTime dateConnexion { get; set; }
        public DateTime dateDeconnexion { get; set; }
        [NotMappedAttribute]
        public Visiteur Visiteur { get; set; }
        
        public Session() { }
        public Session(string num)
        {
            numero = num;
            dateConnexion = DateTime.Now;
            dateDeconnexion = DateTime.Now;
        }

        
        public void DemanderFormulaireInscriptionMembre()
        {
            // Affiche la demande de formulaire
        }

        public void AfficherFormulaireInscriptionMembre()
        {
            // Affiche les champs d'inscription
        }

        public void ConfirmerFormulaireInscriptionMembre(Membre membre)
        {
            // Valide et enregistre le nouveau membre
        }

        
        public void DemanderFormulaireInscriptionAdmin()
        {
            // Demande de créer un compte admin
        }

        public void ConfirmerInscriptionAdmin(Administrateur admin)
        {
            // Valide et enregistre un admin
        }

        
        public void DemanderFormOuvertureSession()
        {
            // Affiche la fenêtre de connexion
        }

        public void AfficherFormOuvertureSession()
        {
            // Formulaire d'ouverture de session
        }

        public bool ValiderConnexion(string identifiant, string motdepasse)
        {
            // Validation identifiant + mot de passe
            // Retourne true/false
            return false;
        }

        public void AfficherMessageConnexionReussiDemanderFormulairerechercheFilm()
        {
            // Message de connexion réussie + afficher un formulaire de recherche
        }

        public void AfficherMessageEchecConnexion()
        {
            // Message d’erreur
        }

        
        public void AfficherFormulaireRechercheFilm()
        {
            // Formulaire pour rechercher un film
        }

        public void RechercherFilm(string criteres)
        {
            // Logique de recherche (titre, acteur, etc.)
        }

        public void AfficherFilm(Film film)
        {
            // Affiche le film trouvé
        }

        public Film SelectionnerFilm()
        {
            // Renvoie le film sélectionné par l’utilisateur
            return null;
        }

        public void AfficherDescriptionFilm(Film film)
        {
            // Affiche les détails du film
        }

        public void VisionnerFilm(Film film)
        {
            // Lancement du visionnement
        }

        /*public void VisualiserDatastreaming(DataStreaming datastream)
        {
            // Affiche la vidéo en continu
        }*/

        
        public void ConsulterHistoriqueTransaction(Membre membre)
        {
            // Liste les transactions du client
        }

        public void AfficherTransaction(Transaction transaction)
        {
            // Affiche une transaction en détail
        }

        public void ConsulterHistoriqueVisionnement(TypePersonne realisateur)
        {
            // Films visionnés d’un réalisateur
        }

        public void AfficherVisionnement(TxVisionnement visionnement)
        {
            // Affichage d’un visionnement
        }
    }
}
