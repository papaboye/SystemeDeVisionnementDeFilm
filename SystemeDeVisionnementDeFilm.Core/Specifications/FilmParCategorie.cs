using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SystemeDeVisionnementDeFilm.Core.Entities;

namespace SystemeDeVisionnementDeFilm.Core.Specifications
{
    public class FilmParCategorie : BaseSpecification<Film>
    {
        public FilmParCategorie(int categorieid) : base(f => f.Categorie.Any(c => c.Id == categorieid))
    {
        AddInclude(f => f.Categorie);
    }
       
    }
}
