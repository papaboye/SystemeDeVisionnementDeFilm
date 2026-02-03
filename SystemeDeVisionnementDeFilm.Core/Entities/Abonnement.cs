using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SystemeDeVisionnementDeFilm.SharedKernel;
using SystemeDeVisionnementDeFilm.SharedKernel.Interfaces;

namespace SystemeDeVisionnementDeFilm.Core.Entities
{
    public class Abonnement : Transaction
    {
        public DateTime valideDepuis {  get; set; }
        public DateTime valideJusqua { get; set; }
        public bool renouvellementAuto { get; set; }
        public AbonnementPlan AbonnementPlan { get; set; }
       
       // public Membre membre { get; set; }

        public Abonnement() { }
        public Abonnement(DateTime validedepuis, DateTime validejusqua, bool renouvellement, AbonnementPlan abonement, string numero, DateTime date, double prix, double montantTaxe, Session session, Membre membre) 
            : base(numero, date, prix, montantTaxe, session, membre)
        {
            valideDepuis = validedepuis;
            valideJusqua = validejusqua;
            renouvellementAuto = renouvellement;
            AbonnementPlan=abonement;
            
        }
    }
   
}
