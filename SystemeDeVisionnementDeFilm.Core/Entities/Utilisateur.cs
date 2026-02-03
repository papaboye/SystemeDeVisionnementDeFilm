using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SystemeDeVisionnementDeFilm.SharedKernel;
using SystemeDeVisionnementDeFilm.SharedKernel.Interfaces;

namespace SystemeDeVisionnementDeFilm.Core.Entities
{
    public class Utilisateur : BaseEntity, IAggregateRoot
    {
        public string nomUsager {  get; set; } 
        public string motDePasse { get; set; }
        public Utilisateur() { }
        public Utilisateur(string nomUsager, string motDePasse)
        {
            this.nomUsager = nomUsager;
            this.motDePasse = motDePasse;
        }

        public virtual Utilisateur ValiderInfoConnexion(string nom, string mdp)
        {
            if (nomUsager == nom && motDePasse == mdp)
                return this;

            return null;
        }
    }
   
}
