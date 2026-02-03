using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;
using SystemeDeVisionnementDeFilm.Core.Entities;
using Transaction = SystemeDeVisionnementDeFilm.Core.Entities.Transaction;


namespace SystemeDeVisionnementDeFilm.Core.Specifications
{
    public class TransactionParMembre : BaseSpecification<Transaction>
    {
        public TransactionParMembre(int membreId)
            : base(x => x.MembreId == membreId)
        {
        }
    }
}
