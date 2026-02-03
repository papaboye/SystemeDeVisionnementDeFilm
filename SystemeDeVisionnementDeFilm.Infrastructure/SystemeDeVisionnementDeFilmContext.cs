using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using SystemeDeVisionnementDeFilm.Core.Entities;

namespace SystemeDeVisionnementDeFilm.Infrastructure
{
    public class SystemeDeVisionnementDeFilmContext : DbContext
    {
        //internal readonly object Categories;

        public DbSet<Membre> Membres { get; set; }
        public DbSet<Film> Films { get; set; }
        public DbSet<Administrateur> Administrateurs { get; set; }
        
        public DbSet<Categorie> Categories { get; set; }
        public DbSet<Personne> Personnes { get; set; }
        public DbSet<Transaction> Transactions { get; set; }
        public DbSet<Compte> Comptes { get; set; }
        

        public DbSet<Remboursement> Remboursements { get; set; }
        public DbSet<Abonnement> Abonnements { get; set; }
        public DbSet<LanguePiste>LanguePistes { get; set; }
        public DbSet<Approvisionnement> Approvisionnements { get; set; }
       
        public DbSet<AbonnementPlan>AbonnementPlans { get; set; }
        public DbSet<Utilisateur> Utilisateurs { get; set; }


        public SystemeDeVisionnementDeFilmContext(DbContextOptions options) : base(options)
        {}
        public SystemeDeVisionnementDeFilmContext()
    : base(new DbContextOptionsBuilder<SystemeDeVisionnementDeFilmContext>()
        .UseSqlServer(@"Server=(localdb)\MSSQLLocalDB;Database=SystemeDeVisionnementDeFilmDB;Trusted_Connection=True;")
        .Options)
        {
        }

    }
}
