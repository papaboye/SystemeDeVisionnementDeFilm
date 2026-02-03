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
    public class Transaction : BaseEntity, IAggregateRoot
    {
        
        public string Numero { get; set; }
        public DateTime Date { get; set; }
        public double Prix { get; set; }
        public double MontantTaxe { get; set; }

        public int? SessionId { get; set; }
        public Session? Session { get; set; }

        public int? MembreId { get; set; }  
        public Membre? Membre { get; set; }  

       
        protected Transaction()
        {
            // requis par EF
        }

        public Transaction(
            string numero,
            DateTime date,
            double prix,
            double montantTaxe,
            Session session,
            Membre membre)
        {
            Numero = numero;
            Date = date;
            Prix = prix;
            MontantTaxe = montantTaxe;

            Session = session;
            SessionId = session.Id;

            Membre = membre;
            MembreId = membre.Id;
        }
    }
}
