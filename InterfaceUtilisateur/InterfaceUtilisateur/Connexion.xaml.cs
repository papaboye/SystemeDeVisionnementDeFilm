using System;
using System.Windows;
using Microsoft.Extensions.DependencyInjection;
using SystemeDeVisionnementDeFilm.Core.Entities;
using SystemeDeVisionnementDeFilm.Core.Interfaces;

namespace InterfaceUtilisateur.InterfaceUtilisateur
{
    public partial class Connexion : Window
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ISessionService _sessionService;

        public Connexion(IServiceProvider serviceProvider, ISessionService sessionService)
        {
            _serviceProvider = serviceProvider;
            _sessionService = sessionService;
            InitializeComponent();
        }

        private async void SeConnecter_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var nom = txtnomUsager.Text?.Trim();
                var mdp = txtmdp.Text ?? string.Empty;

                if (string.IsNullOrWhiteSpace(nom) || string.IsNullOrWhiteSpace(mdp))
                {
                    MessageBox.Show("Nom d'usager et mot de passe requis.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var user = await _sessionService.ValiderConnexionAsync(nom, mdp);
                if (user == null)
                {
                    MessageBox.Show("Identifiants invalides.", "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                
                if (user is Administrateur)
                {
                    var adminWin = _serviceProvider.GetRequiredService<PageAdministration>();
                    adminWin.Show();
                }
                else 
                {
                    var membreWin = _serviceProvider.GetRequiredService<PageMembre>();
                    membreWin.Show();
                }

                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}