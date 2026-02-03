using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SystemeDeVisionnementDeFilm.SharedKernel;
using SystemeDeVisionnementDeFilm.SharedKernel.Interfaces;

namespace SystemeDeVisionnementDeFilm.Core.Entities
{
    public class TxVisionnement : Transaction
    {
        public ModeAcces modeAcces {  get; set; }
        public Film Film { get; set; }
        public Paiement Paiement { get; set; }
        public Personne Realisateur { get; set; }
        public TxVisionnement() { }
        public TxVisionnement(string num, DateTime date, double prix, double montantTaxe, Session session, Membre membre) 
        {
           
            //date =
        }
        public static TxVisionnement ConsulterHistoriquePourUnRealisateur(Personne realisateur)
        {
            /* if (realisateur.typePersonne != TypePersonne)
                 return null;  // On ne consulte que des réalisateurs

             List<TxVisionnement> tousLesVisionnements = new List<TxVisionnement>();

             // Retourne le dernier visionnement d’un film de ce réalisateur
             return tousLesVisionnements
                 .Where(tx => tx.Realisateur != null && tx.Realisateur.nom == realisateur.Nom)
                 .OrderByDescending(tx => tx.DateVisionnement)
                 .FirstOrDefault();*/
            return null;// a corriger par la suite
        }
    }
}
