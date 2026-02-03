using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SystemeDeVisionnementDeFilm.SharedKernel;
using SystemeDeVisionnementDeFilm.SharedKernel.Interfaces;

namespace SystemeDeVisionnementDeFilm.Core.Entities
{
    public class Categorie : BaseEntity, IAggregateRoot
    {
        public string numero {  get; set; }
        public string nom { get; set; }
        public List<Film> Film { get; set; }
        public List<Membre >Membre { get; set; }

        public Categorie() { }
        public Categorie(string nmro, string nm, List<Membre> membre, List<Film> film) {
            numero = nmro;
            nom = nm;
            Film = film;
            Membre = membre;

        }
    }
}
