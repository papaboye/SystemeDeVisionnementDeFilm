using System;
using System.Windows;
using Microsoft.Extensions.DependencyInjection;
using SystemeDeVisionnementDeFilm.Core.Interfaces;

namespace InterfaceUtilisateur.InterfaceUtilisateur
{
    public partial class Accueil : Window
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ICatalogueService _catalogueService;

        public Accueil(IServiceProvider serviceProvider, ICatalogueService catalogueService)
        {
            _serviceProvider = serviceProvider;
            _catalogueService = catalogueService ?? throw new ArgumentNullException(nameof(catalogueService));
            InitializeComponent();
            Loaded += Accueil_Loaded;
        }

        private async void Accueil_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                var films = await _catalogueService.ObtenirCatalogueAsync();
                FilmsList.ItemsSource = films;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Impossible de charger les films : {ex.Message}", "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void MenuConnexion_Click(object sender, RoutedEventArgs e)
        {
            var fen = _serviceProvider.GetRequiredService<Connexion>();
            fen.ShowDialog();
        }

        private void MenuInscrire_Click(object sender, RoutedEventArgs e)
        {
            var fen = _serviceProvider.GetRequiredService<Inscription>();
            fen.ShowDialog();
        }

        private void Visionner_Click(object sender, RoutedEventArgs e)
        {
            var id = (int)((FrameworkElement)sender).Tag;
       
        }
    }
}