using System;
using System.Windows;
using SystemeDeVisionnementDeFilm.Core;
using SystemeDeVisionnementDeFilm.Core.Entities;
using SystemeDeVisionnementDeFilm.Core.Interfaces;

namespace InterfaceUtilisateur.InterfaceUtilisateur
{
    public partial class AjoutFilm : Window
    {
        private readonly IAdministrationService _administrationService;

        public AjoutFilm(IAdministrationService administration)
        {
            _administrationService = administration ;
            InitializeComponent();

            
            cmbStatut.ItemsSource = new[] { "Disponible", "Indisponible", "EnPromotion" };
            cmbStatut.SelectedIndex = 0;
        }

        private async void Sauvegarder_Click(object sender, RoutedEventArgs e)
        {
            
            if (string.IsNullOrWhiteSpace(txtTitre.Text))
            {
                MessageBox.Show("Le titre est requis.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!int.TryParse(txtAnnee.Text, out int annee))
            {
                MessageBox.Show("Année invalide.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!int.TryParse(txtDuree.Text, out int duree))
            {
                MessageBox.Show("Durée invalide.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var film = new Film
            {
                titre = txtTitre.Text.Trim(),
                anneeSortie = annee,
                duree = duree,
                synopsis = txtSynopsis.Text?.Trim(),
                motsCles = txtMotCles.Text?.Trim(),
                statut = cmbStatut.SelectedIndex switch
                {
                    0 => StatuDisponible.Disponible,
                    1 => StatuDisponible.Retire,
                    2 => StatuDisponible.Prochainement,
                    _ => StatuDisponible.Disponible
                }
            };

            try
            {
                await _administrationService.AjouterFilm(film);
                MessageBox.Show("Film ajouté avec succès.", "Succès", MessageBoxButton.OK, MessageBoxImage.Information);
                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors de l'enregistrement : {ex.Message}", "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Annuler_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}