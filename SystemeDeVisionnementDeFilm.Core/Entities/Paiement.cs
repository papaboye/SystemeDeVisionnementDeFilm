using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SystemeDeVisionnementDeFilm.SharedKernel;
using SystemeDeVisionnementDeFilm.SharedKernel.Interfaces;

namespace SystemeDeVisionnementDeFilm.Core.Entities
{
    public class Paiement : BaseEntity,  IAggregateRoot
    {
        public string numero {  get; set; }
        public double montant {  get; set; }
        public DateTime date { get; set; }
        public Compte compte { get; private set; }

        [NotMappedAttribute]
        public CarteCredit CarteCredit { get; set; }
        public Abonnement Abonnement { get; set; }
        public int abonnementId { get; set; }
        public TxVisionnement TxVisionnement { get; set; }


        public Paiement() { }
    }
}
