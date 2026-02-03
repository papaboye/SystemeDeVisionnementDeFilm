using System;
using System.Windows;
using SystemeDeVisionnementDeFilm.Core.Entities;
using SystemeDeVisionnementDeFilm.Core.Interfaces;

namespace InterfaceUtilisateur.InterfaceUtilisateur
{
    /// <summary>
    /// Interaction logic for ModifierFilm.xaml
    /// </summary>
    public partial class ModifierFilm : Window
    {
        private readonly IAdministrationService _administrationService;
        private Film _film;

        public ModifierFilm(Film film, IAdministrationService administrationService)
        {
            _film = film ?? throw new ArgumentNullException(nameof(film));
            _administrationService = administrationService ?? throw new ArgumentNullException(nameof(administrationService));

            InitializeComponent();

            
            txtTitre.Text = _film.titre;
            txtAnnee.Text = _film.anneeSortie.ToString();
            txtDuree.Text = _film.duree.ToString();
            txtSynopsis.Text = _film.synopsis;
            txtMotCles.Text = _film.motsCles;
            
            try
            {
                cmbStatut.SelectedItem = _film.statut.ToString();
            }
            catch { }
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

            _film.titre = txtTitre.Text.Trim();
            _film.anneeSortie = annee;
            _film.duree = duree;
            _film.synopsis = txtSynopsis.Text?.Trim();
            _film.motsCles = txtMotCles.Text?.Trim();

            
            if (cmbStatut?.SelectedItem is string s)
            {
                if (Enum.TryParse<SystemeDeVisionnementDeFilm.Core.StatuDisponible>(s, out var st))
                    _film.statut = st;
            }

            try
            {
                await _administrationService.ModifierFilm(_film);
                MessageBox.Show("Film modifié.", "Succès", MessageBoxButton.OK, MessageBoxImage.Information);
                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors de la modification : {ex.Message}", "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Annuler_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}