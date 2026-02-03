using System;
using System.Threading.Tasks;
using System.Windows;
using SystemeDeVisionnementDeFilm.Core.Entities;
using SystemeDeVisionnementDeFilm.Core.Interfaces;

namespace InterfaceUtilisateur.InterfaceUtilisateur
{
    /// <summary>
    /// Interaction logic for Inscription.xaml
    /// </summary>
    public partial class Inscription : Window
    {
        private readonly IUtilisateurRepository _utilisateurRepository;
        private readonly IServiceProvider _serviceProvider;

        public Inscription(IUtilisateurRepository utilisateurRepository, IServiceProvider serviceProvider)
        {
            InitializeComponent();
            _utilisateurRepository = utilisateurRepository ?? throw new ArgumentNullException(nameof(utilisateurRepository));
            _serviceProvider = serviceProvider;
        }

        private void Quitter_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private async void Confirmer_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtNomUsager.Text) ||
                    string.IsNullOrWhiteSpace(pwdMotDePasse.Password))
                {
                    MessageBox.Show("Veuillez remplir les champs obligatoires (Nom d'usager, Mot de passe).",
                        "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var utilisateur = new Utilisateur
                {
                    nomUsager = txtNomUsager.Text.Trim(),
                    motDePasse = pwdMotDePasse.Password
                };

                await _utilisateurRepository.AddAsync(utilisateur);

                MessageBox.Show($"Inscription réussie — Id généré = {utilisateur.Id}", "Succès",
                    MessageBoxButton.OK, MessageBoxImage.Information);

                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Erreur",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}