using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using SystemeDeVisionnementDeFilm.Core;
using SystemeDeVisionnementDeFilm.Core.Entities;
using SystemeDeVisionnementDeFilm.Core.Interfaces;
using SystemeDeVisionnementDeFilm.Core.Services;
using SystemeDeVisionnementDeFilm.Core.Specifications;
using SystemeDeVisionnementDeFilm.Infrastructure;
using SystemeDeVisionnementDeFilm.Infrastructure.Repositories;
using SystemeDeVisionnementDeFilm.SharedKernel.Interfaces;


namespace SystemeDeVisionnementDeFilm.ConsoleTestApp
{
    internal class Program
    {

        static void Main(string[] args)
        {



            //Accu

            //Console.WriteLine("\n===== FIN TEST =====");
            //await TestAjouterFilm();
            //await Test2();
            // Console.ReadKey();
            //await AjouterCategorie();
            // await TestRecherche();
            //await TestFilmParTitre();
            //await AjouterFilmProf();
            // Console.ReadKey();

            //Test 4 a marche
        }
        static async Task AjouterFilmProf()
            {
                using (SystemeDeVisionnementDeFilmContext context = new SystemeDeVisionnementDeFilmContext())
                {
                    IFilmRepository filmRepository = new FilmRepository(context);
                    IUtilisateurRepository utilisateurRepository = new UtilisateurRepository(context);
                    IAdministrationService administration = new AdministrationService(filmRepository, utilisateurRepository);
                    Film film = new Film("566", "salut", "qwer", 12, 13, "tet", StatuDisponible.Retire);
                    await administration.AjouterFilm(film);
                }


            }
            //Ajouter ca a marcher
            static async Task AjouterCategorie()
            {
                using var context = new SystemeDeVisionnementDeFilmContext();
                var categorie = new Categorie
                {
                    nom = "drame"

                };
                context.Categories.Add(categorie);
                Console.WriteLine("DB = " + context.Database.GetDbConnection().Database);
                Console.WriteLine("Conn = " + context.Database.GetDbConnection().ConnectionString);
                Console.WriteLine("CanConnect = " + context.Database.CanConnect());
                await context.SaveChangesAsync();

                Console.WriteLine($"✅ Film ajouté : Id={categorie.Id} - {categorie.nom}");


                var categories = await context.Categories.AsNoTracking().ToListAsync();
                Console.WriteLine("=== Films en base ===");
                foreach (var c in categories)
                {
                    Console.WriteLine($"- Id={c.Id} | {c.nom}");
                }
            }
            //Test2 RechercherFilm

            //RechercherFilm par id test2 ca a marche aussi
            static async Task TestRecherche()
            {
                using (SystemeDeVisionnementDeFilmContext context = new SystemeDeVisionnementDeFilmContext())
                {
                    IAsyncRepository<Film> ar = new EfRepository<Film>(context);
                    Film film = await ar.GetByIdAsync(1);
                    if (film != null)
                        System.Console.WriteLine(film.titre);
                }
            }
            //rechercher par titre Test 3 ca a marche aussi
            static async Task TestFilmParTitre()
            {
                using (SystemeDeVisionnementDeFilmContext context = new SystemeDeVisionnementDeFilmContext())
                {

                    FilmParTitre spec = new FilmParTitre("Prison Break");
                    IFilmRepository filmRepository = new FilmRepository(context);
                    List<Film> films = (List<Film>)await filmRepository.ListAsync(spec);
                    Film film = films.FirstOrDefault();

                    if (film != null)
                        System.Console.WriteLine(film.synopsis);
                    else
                        System.Console.WriteLine("Introuvable");
                }
                /*static async Task TestAjouterFilm()
                {
                    using var context = new SystemeDeVisionnementDeFilmContext();


                    var film = new Film
                    {

                        titre = "Prison Break",
                        synopsis = "Une série sur l'évasion d'une prison de haute sécurité.",

                    };

                    context.Films.Add(film);
                    Console.WriteLine("DB = " + context.Database.GetDbConnection().Database);
                    Console.WriteLine("Conn = " + context.Database.GetDbConnection().ConnectionString);
                    Console.WriteLine("CanConnect = " + context.Database.CanConnect());
                    await context.SaveChangesAsync();

                    Console.WriteLine($"✅ Film ajouté : Id={film.Id} - {film.titre}");

                    // 2) lire et afficher
                    var films = await context.Films.AsNoTracking().ToListAsync();
                    Console.WriteLine("=== Films en base ===");
                    foreach (var f in films)
                    {
                        Console.WriteLine($"- Id={f.Id} | {f.titre}");
                    }
                }

                /*static async Task Test3()
                {
                    using (SystemeDeVisionnementDeFilmContext context = new SystemeDeVisionnementDeFilmContext())
                    {
                        FilmParCategorie spec = new FilmParCategorie("drame");
                        IFilmRepository filmRepository= new
                    }
                }
                static async Task AjoutMembre()
                {
                    /*using (SystemeDeVisionnementDeFilmContext context= new SystemeDeVisionnementDeFilmContext())
                    {
                        IUtilisateurRepository utilisateurRepository=new UtilisateurRepository(context);
                        Membre membre = new Membre("weer", "jjj");
                        await AdministrationService.AjouterMembre(membre);
                    }ng (SystemeDeVisionnementDeFilmContext context = new SystemeDeVisionnementDeFilmContext())
                    {
                        IUtilisateurRepository utilisateurRepository = new UtilisateurRepository(context);

                        IAdministrationService administrationService =
                            new AdministrationService(utilisateurRepository);

                        Membre membre = new Membre("weer", "jjj"); // adapte au constructeur réel (email, mdp, nom, etc.)

                        await administrationService.AjouterMembre(membre);

                        Console.WriteLine($"✅ Membre ajouté : Id={membre.Id}");
                    }


                }*/
                //Ajout Film avec film Test 4

            
        }
    }
}
    


