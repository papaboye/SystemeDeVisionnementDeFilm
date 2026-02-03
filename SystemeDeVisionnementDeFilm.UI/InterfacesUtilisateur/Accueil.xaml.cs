using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using SystemeDeVisionnementDeFilm.Core.Interfaces;
using SystemeDeVisionnementDeFilm.Core.Services;
using SystemeDeVisionnementDeFilm.Infrastructure;

namespace InterfaceUtilisateur.InterfaceUtilisateur
{
    /// <summary>
    /// Interaction logic for Accueil.xaml
    /// </summary>
    public partial class Accueil : Window
    {
       private readonly ICatalogueService _catalogueService;
        public Accueil()
        {
            InitializeComponent();
            var db = new SystemeDeVisionnementDeFilmContext();
            _catalogueService = new CatalogueService(); // A corriger par la suite

        }
        private async void AccueilEcran(object sender, ExecutedRoutedEventArgs e)
        {
            var films = await _catalogueService.ObtenirCatalogueAsync();

        }
        private void Visionner_Click(object sender, RoutedEventArgs e)
        {
            var id = (int)((Button)sender).Tag;
            // TODO: ouvrir page visionnement
        }
       private void Seconnecter(object sender, ExecutedRoutedEventArgs e)
        {

        }
        private void MonCompte()
        {

        }
    }
}
