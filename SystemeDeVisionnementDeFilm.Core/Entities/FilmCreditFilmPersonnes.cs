using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SystemeDeVisionnementDeFilm.Core.Entities
{
    public class FilmCreditFilmPersonnes
    {
        public Film film {  get; set; }
        public TypeRole role { get; set; }
        public Personne Personne { get; set; }
        public FilmCreditFilmPersonnes() { }


    }
}
