using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using SystemeDeVisionnementDeFilm.Core.Entities;

namespace SystemeDeVisionnementDeFilm.Core.Specifications
{
    internal class FilmParMotsCles : BaseSpecification<Film>
    {
        private static Expression<Func<Film, bool>> BuildCriteria(string criteres)
        {
            return f =>
                   f.titre.Contains(criteres)
                || f.motsCles.Contains(criteres)
                || f.synopsis.Contains(criteres);
        }

        public FilmParMotsCles(string criteres, int item, int nbItem)
            : base(BuildCriteria(criteres))
        {
            ApplyPaging(item, nbItem);
            ApplyOrderBy(f => f.titre);
        }
    }
}
