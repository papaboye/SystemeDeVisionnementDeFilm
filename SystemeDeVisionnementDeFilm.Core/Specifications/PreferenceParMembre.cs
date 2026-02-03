using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using SystemeDeVisionnementDeFilm.Core.Entities;

namespace SystemeDeVisionnementDeFilm.Core.Specifications
{
    public class PreferenceParMembre : BaseSpecification<Membre>
    {
        public PreferenceParMembre(Expression<Func<Membre, bool>> criteria) : base(criteria)
        {
        }
    }
}
