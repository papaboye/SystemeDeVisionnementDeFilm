using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SystemeDeVisionnementDeFilm.Core.Entities;

namespace SystemeDeVisionnementDeFilm.Core.Specifications
{
    public class FilmParTitre : BaseSpecification<Film>
    {
        public FilmParTitre(string titre) : base (Film => Film.titre==titre) {
        }
    }
}
