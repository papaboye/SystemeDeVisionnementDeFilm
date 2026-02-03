using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SystemeDeVisionnementDeFilm.SharedKernel;
using SystemeDeVisionnementDeFilm.SharedKernel.Interfaces;

namespace SystemeDeVisionnementDeFilm.Core.Entities
{
    public class BandeAnnonce : BaseEntity, IAggregateRoot
    {
        public string numero {  get; set; }
        public string nom {  get; set; }
        public Film Film { get; set; }
        public BandeAnnonce() { }
        public BandeAnnonce(string numero, string nom, Film film)
        {
            this.numero = numero;
            this.nom = nom;
            Film = film;
        }
    }
}
