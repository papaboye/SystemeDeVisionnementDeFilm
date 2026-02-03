using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SystemeDeVisionnementDeFilm.SharedKernel;
using SystemeDeVisionnementDeFilm.SharedKernel.Interfaces;

namespace SystemeDeVisionnementDeFilm.Core.Entities
{
    public class Compte : BaseEntity, IAggregateRoot
    {
        public string numero {  get; set; }
        public double solde { get; set; }
        public Membre Membre { get; set; }
        public int membreId { get; set; }
        //public CarteCredit CarteCredit { get; set; }
        public Compte() { }
        public Compte(string num, double Solde) 
        {
            numero = num; 
            solde = Solde;
        }
    }
}
