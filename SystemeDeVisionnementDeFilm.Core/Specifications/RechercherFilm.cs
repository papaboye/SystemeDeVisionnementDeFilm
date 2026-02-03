using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using SystemeDeVisionnementDeFilm.Core.Entities;

namespace SystemeDeVisionnementDeFilm.Core.Specifications
{
    public class RechercherFilm : BaseSpecification<Film>
    {
        public RechercherFilm(Expression<Func<Film, bool>> criteria) : base(criteria)
        {
        }
    }
}
