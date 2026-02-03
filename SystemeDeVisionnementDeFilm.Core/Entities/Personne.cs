using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SystemeDeVisionnementDeFilm.SharedKernel;
using SystemeDeVisionnementDeFilm.SharedKernel.Interfaces;

namespace SystemeDeVisionnementDeFilm.Core.Entities
{
    public class Personne : BaseEntity, IAggregateRoot
    {
        public string numero {  get; set; }
        public string pays { get; set; }
        public TypePersonne typePersonne { get; set; }
        public List<Film>Films { get; set; }
        public Personne() { }
        public Personne(string numero, string pays, TypePersonne typePersonne, List<Film> films)
        {
            this.numero = numero;
            this.pays = pays;
            this.typePersonne = typePersonne;
            Films = films;
        }
    }
}
