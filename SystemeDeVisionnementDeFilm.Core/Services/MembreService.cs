using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SystemeDeVisionnementDeFilm.Core.Entities;
using SystemeDeVisionnementDeFilm.Core.Interfaces;

namespace SystemeDeVisionnementDeFilm.Core.Services
{
    public class MembreService : IMembreService
    {
        private readonly IUtilisateurRepository _utilisateurRepository;
        private readonly ITransactionRepository _transactionRepository;
        private readonly IPaiementRepository _paiementRepository;

        public MembreService(IUtilisateurRepository utilisateurRepository, ITransactionRepository transactionRepository, IPaiementRepository paiementRepository)
        {
            _utilisateurRepository = utilisateurRepository;
            _transactionRepository = transactionRepository;
            _paiementRepository = paiementRepository;
        }

        public async Task CreateMembreAsync(Membre membre)
        {
            await _utilisateurRepository.AddAsync(membre);
        }

        public async Task UpdateMemnre(Membre membre)
        {
            await _utilisateurRepository.UpdateAsync(membre);
        }

        public async Task DeleteMembreAsync(Membre membre)
        {
            await _utilisateurRepository.DeleteAsync(membre);
        }

        public async Task Abonner(int membreId, Abonnement abonnement)
        {
            if (abonnement == null) return;
            var membre = await _utilisateurRepository.GetByMembreAsync(membreId);
            if (membre == null) return;

            abonnement.Membre = membre;
            abonnement.MembreId = membre.Id;
            if (abonnement.Date == default) abonnement.Date = DateTime.Now;
            if (string.IsNullOrWhiteSpace(abonnement.Numero)) abonnement.Numero = Guid.NewGuid().ToString();

            await _transactionRepository.AddAsync(abonnement);
        }

        public async Task<Abonnement> AbonnerAsync(int membreId, Abonnement abonnement)
        {
            if (abonnement == null) throw new ArgumentNullException(nameof(abonnement));
            var membre = await _utilisateurRepository.GetByMembreAsync(membreId);

            abonnement.Membre = membre;
            abonnement.MembreId = membre.Id;
            if (abonnement.Date == default) abonnement.Date = DateTime.Now;
            if (string.IsNullOrWhiteSpace(abonnement.Numero)) abonnement.Numero = Guid.NewGuid().ToString();

            await _transactionRepository.AddAsync(abonnement);
            return abonnement;
        }

        public async Task ApprovisionnerCompte(int membreId, decimal montant)
        {
            if (montant <= 0) return;

            var membre = await _utilisateurRepository.GetMembreByIdWithCompteAsync(membreId);
            if (membre == null) return;
            if (membre.Compte == null) throw new InvalidOperationException("Le membre n'a pas de compte.");

            membre.Compte.solde += (double)montant;
            await _utilisateurRepository.UpdateAsync(membre);

            var t = new Transaction(
                numero: Guid.NewGuid().ToString(),
                date: DateTime.Now,
                prix: (double)montant,
                montantTaxe: 0,
                session: null,
                membre: membre
            );
            await _transactionRepository.AddAsync(t);
        }

        public async Task<double> ConsulterSolde(int membreId)
        {
            var membre = await _utilisateurRepository.GetMembreByIdWithCompteAsync(membreId);
            if (membre == null || membre.Compte == null) return 0;
            return membre.Compte.solde;
        }

        public async Task<IReadOnlyList<Transaction>> ConsulterHistoriqueTransaction(int membreId)
        {
            return await _transactionRepository.ListByMembreIdAsync(membreId);
        }

        public async Task DemanderRemboursement(int membreId, int transactionId)
        {
            var tx = await _transactionRepository.GetByIdWithSessionAsync(transactionId);
            if (tx == null) throw new InvalidOperationException("Transaction introuvable.");
            if (tx.MembreId != membreId) throw new InvalidOperationException("Transaction n'appartient pas au membre.");

            var membre = await _utilisateurRepository.GetMembreByIdWithCompteAsync(membreId);
            if (membre == null) throw new InvalidOperationException("Membre introuvable.");

            var remb = new Remboursement
            {
                Numero = Guid.NewGuid().ToString(),
                Date = DateTime.Now,
                Prix = tx.Prix,
                MontantTaxe = 0,
                Session = null,
                SessionId = null,
                Membre = membre,
                MembreId = membre.Id,
                Compte = membre.Compte
            };

            if (membre.Compte == null) throw new InvalidOperationException("Le membre n'a pas de compte.");
            membre.Compte.solde += tx.Prix;

            await _transactionRepository.AddAsync(remb);
            await _utilisateurRepository.UpdateAsync(membre);
        }

        public async Task Payer(int membreid, int transactionid)
        {
            var tx = await _transactionRepository.GetByIdWithSessionAsync(transactionid);
            if (tx == null) throw new InvalidOperationException("Transaction introuvable.");

            var membre = await _utilisateurRepository.GetMembreByIdWithCompteAsync(membreid);
            if (membre == null) throw new InvalidOperationException("Membre introuvable.");
            if (membre.Compte == null) throw new InvalidOperationException("Le membre n'a pas de compte.");

            double montant = tx.Prix;
            if (membre.Compte.solde < montant) throw new InvalidOperationException("Solde insuffisant.");

            membre.Compte.solde -= montant;
            await _utilisateurRepository.UpdateAsync(membre);

            var paymentTx = new Transaction(
                numero: Guid.NewGuid().ToString(),
                date: DateTime.Now,
                prix: montant,
                montantTaxe: tx.MontantTaxe,
                session: null,
                membre: membre
            );
            await _transactionRepository.AddAsync(paymentTx);
        }


        public async Task VisionnerFilm(int membreId, Session session, double prix)
        {
            if (session == null) throw new ArgumentNullException(nameof(session));
            if (prix <= 0) throw new ArgumentException("Le prix doit être strictement positif.", nameof(prix));

            var membre = await _utilisateurRepository.GetMembreByIdWithCompteAsync(membreId);
            if (membre == null) throw new InvalidOperationException("Membre introuvable.");
            if (membre.Compte == null) throw new InvalidOperationException("Le membre n'a pas de compte.");

            if (membre.Compte.solde < prix) throw new InvalidOperationException("Solde insuffisant pour visionner le film.");

            
            membre.Compte.solde -= prix;
            await _utilisateurRepository.UpdateAsync(membre);

           
            var visionTx = new Transaction(
                numero: Guid.NewGuid().ToString(),
                date: DateTime.Now,
                prix: prix,
                montantTaxe: 0,
                session: session,
                membre: membre
            );

            await _transactionRepository.AddAsync(visionTx);
        }
    }
}