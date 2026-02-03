using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Extensions.DependencyInjection;
using SystemeDeVisionnementDeFilm.Core.Entities;
using SystemeDeVisionnementDeFilm.Core.Interfaces;

namespace InterfaceUtilisateur.InterfaceUtilisateur
{
    public partial class PageAdministration : Window
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly IAdministrationService _administrationService;
        private readonly ITransactionRepository _transactionRepository;

        public PageAdministration(IServiceProvider service, IAdministrationService administrationService, ITransactionRepository transactionRepository)
        {
            _serviceProvider = service;
            _administrationService = administrationService;
            _transactionRepository = transactionRepository;
            InitializeComponent();

            Loaded += PageAdministration_Loaded;
        }

        private async void PageAdministration_Loaded(object sender, RoutedEventArgs e)
        {
            await LoadFilmsAsync();
            await LoadTransactionsAsync();
            DataContext = this;
        }

        public List<Film> Films { get; set; } = new();

        private async Task LoadFilmsAsync()
        {
            try
            {
                var films = await _administrationService.ListerFilmsAsync();
                Films = films?.ToList() ?? new List<Film>();
                FilmsDataGrid.ItemsSource = Films;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors du chargement des films : {ex.Message}", "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async Task LoadTransactionsAsync()
        {
            try
            {
                var txs = await _transactionRepository.ListAllAsync();
                TransactionsDataGrid.ItemsSource = txs;
         
                double total = txs?.Sum(t => t.Prix) ?? 0;
                txtSolde.Text = $"{total:N2} $";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors du chargement des transactions : {ex.Message}", "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async void AjouterFilm_Click(object sender, RoutedEventArgs e)
        {
            var win = _serviceProvider.GetRequiredService<AjoutFilm>();
            var result = win.ShowDialog();
            
            await LoadFilmsAsync();
        }

        private async void ModifierFilm_RowClick(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.DataContext is Film film)
            {
                
                var modifier = new ModifierFilm(film, _administrationService);
                modifier.Owner = this;
                var res = modifier.ShowDialog();
                if (res == true)
                {
                    await LoadFilmsAsync();
                }
            }
        }

        private async void SupprimerFilm_RowClick(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.DataContext is Film film)
            {
                var confirm = MessageBox.Show($"Supprimer le film '{film.titre}' ?", "Confirmation", MessageBoxButton.YesNo, MessageBoxImage.Question);
                if (confirm == MessageBoxResult.Yes)
                {
                    try
                    {
                        await _administrationService.SupprimerFilm(film);
                        await LoadFilmsAsync();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Erreur lors de la suppression : {ex.Message}", "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
        }

        private void ConsulterTransaction_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.DataContext is SystemeDeVisionnementDeFilm.Core.Entities.Transaction tx)
            {
                MessageBox.Show($"Transaction #{tx.Id}\nDate: {tx.Date}\nPrix: {tx.Prix}\nTaxe: {tx.MontantTaxe}\nMembreId: {tx.MembreId}", "Transaction", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }
    }
}