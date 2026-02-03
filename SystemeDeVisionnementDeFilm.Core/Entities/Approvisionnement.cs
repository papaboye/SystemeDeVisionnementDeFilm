using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SystemeDeVisionnementDeFilm.SharedKernel;
using SystemeDeVisionnementDeFilm.SharedKernel.Interfaces;

namespace SystemeDeVisionnementDeFilm.Core.Entities
{
    public class Approvisionnement : Transaction
    {
        public Compte Compte { get; set; }
        public Approvisionnement() { }
        public Approvisionnement(Compte compte)
        {
            Compte = compte;
        }
    }
}
