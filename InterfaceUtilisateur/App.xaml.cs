using System.Configuration;
using System.Data;
using System.Windows;
using InterfaceUtilisateur.InterfaceUtilisateur;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using SystemeDeVisionnementDeFilm.Core.Interfaces;
using SystemeDeVisionnementDeFilm.Core.Services;
using SystemeDeVisionnementDeFilm.Infrastructure;
using SystemeDeVisionnementDeFilm.Infrastructure.Repositories;


namespace SystemeDeVisionnementDeFilm.InterfaceUtilisateur
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        private IHost _host;

        public App()
        {
            _host = new HostBuilder()
                .ConfigureServices((hostContext, services) =>
                {
                    services.AddDbContext<SystemeDeVisionnementDeFilmContext>(options =>
                        options.UseSqlServer(@"Server=(localdb)\MSSQLLocalDB;Database=SystemeDeVisionnementDeFilmDB;Trusted_Connection=True;"));

                    services.AddScoped<ISessionService, SessionService>();
                    services.AddScoped<IAdministrationService, AdministrationService>();
                    services.AddScoped<IMembreService, MembreService>();
                    services.AddScoped<IUtilisateurRepository, UtilisateurRepository>();
                    services.AddScoped<IFilmRepository, FilmRepository>();
                    services.AddScoped<ISessionRepository, SessionRepository>();
                    services.AddScoped<ITransactionRepository, TransactionRepository>();
                    services.AddScoped<ITxVisionnementRepository, TxVisionnementRepository>();
                    services.AddScoped<IUtilisateurRepository, UtilisateurRepository>();
                    services.AddScoped<ICatalogueService, CatalogueService>();
                    services.AddTransient<ModifierFilm>();

                    
                    services.AddSingleton<Accueil>();
                    services.AddTransient<Inscription>();
                    services.AddTransient<AjoutFilm>();
                    services.AddTransient<Connexion>();
                    services.AddTransient<PageAdministration>();
                    services.AddTransient<PageMembre>();
                    services.AddTransient<FormulairePlanAbonnement>();
                    //services.AddTransient<PageMembre>(FormulaireDemandeRemboursement);
                    //services.AddTransient<PageMembre>();formulairedemanderemboursement
                    //services.AddTransient<PageMembre>();formulairepaiement
                })
                .Build();
        
        }

        protected override async void OnStartup(StartupEventArgs e)
        {
            await _host.StartAsync();

            using (var scope = _host.Services.CreateScope())
            {
                try
                {
                    var accueil = scope.ServiceProvider.GetRequiredService<Accueil>();
                    accueil.Show(); 
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Erreur");
                    Shutdown();
                }
            }

            base.OnStartup(e);
        }
        protected override async void OnExit(ExitEventArgs e)
        {
            await _host.StopAsync();
            _host.Dispose();
            base.OnExit(e);
        }
    }

}
