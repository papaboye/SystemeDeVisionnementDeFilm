using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SystemeDeVisionnementDeFilm.Core.Entities;

namespace SystemeDeVisionnementDeFilm.Infrastructure.Repositories
{
    internal class PersonneRepository : EfRepository<Personne>
    {
        public PersonneRepository(SystemeDeVisionnementDeFilmContext systemeDeVisionnementDeFilmContext) : base(systemeDeVisionnementDeFilmContext)
        {
        }
    }
}
