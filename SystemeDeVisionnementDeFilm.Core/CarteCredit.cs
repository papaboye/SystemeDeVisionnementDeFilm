using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SystemeDeVisionnementDeFilm.Core.Entities;

namespace SystemeDeVisionnementDeFilm.Core
{
    [NotMapped]
    public class CarteCredit
    {
        public string numeroCarteCredit {  get; set; }
        public string titulaire {  get; set; }
        public DateTime dateExpiration { get; set; }
        public int compteId { get; set; }
        public Compte Compte { get; set; }
    }
}
