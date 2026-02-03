using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SystemeDeVisionnementDeFilm.SharedKernel;
using SystemeDeVisionnementDeFilm.SharedKernel.Interfaces;

namespace SystemeDeVisionnementDeFilm.Core.Entities
{
    public class Administrateur : Utilisateur
    {
        public Administrateur() : base() { }

        public Administrateur(string nomUsager, string motDePasse)
            : base(nomUsager, motDePasse)
        {
        }

        public override Utilisateur ValiderInfoConnexion(string nomusager, string motDePasse)
        {
            if (this.nomUsager == nomusager && this.motDePasse == motDePasse)
            {
                return this;
            }

            return null;
        }
    }
}