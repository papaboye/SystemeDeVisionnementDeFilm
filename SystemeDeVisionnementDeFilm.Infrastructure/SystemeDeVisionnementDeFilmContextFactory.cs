using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace SystemeDeVisionnementDeFilm.Infrastructure
{
    public class SystemeDeVisionnementDeFilmContextFactory : IDesignTimeDbContextFactory<SystemeDeVisionnementDeFilmContext>
    {
        public SystemeDeVisionnementDeFilmContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<SystemeDeVisionnementDeFilmContext>();
            optionsBuilder.UseSqlServer(@"Server=(localdb)\MSSQLLocalDB;Database=SystemeDeVisionnementDeFilmDB;Trusted_Connection=True;");

            return new SystemeDeVisionnementDeFilmContext (optionsBuilder.Options);
        }

    }
}
