using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SystemeDeVisionnementDeFilm.Core.Entities;

namespace SystemeDeVisionnementDeFilm.Core.Interfaces
{
    public interface IMembreService
    {
        Task CreateMembreAsync(Membre membre);

        Task UpdateMemnre(Membre membre);

        Task DeleteMembreAsync(Membre membre);

        Task Abonner(int membreId, Abonnement abonnement);

        Task ApprovisionnerCompte(int membreId, decimal montant);

        Task<double> ConsulterSolde(int membreId);

        Task DemanderRemboursement(int membreId, int transactionId);
        Task<IReadOnlyList<Transaction>> ConsulterHistoriqueTransaction(int membreId);
        Task Payer(int membreid, int transactionid);

        
        Task VisionnerFilm(int membreId, Session session, double prix);
    }
}