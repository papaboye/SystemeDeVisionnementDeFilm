using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SystemeDeVisionnementDeFilm.SharedKernel;
using SystemeDeVisionnementDeFilm.SharedKernel.Interfaces;

namespace SystemeDeVisionnementDeFilm.Core.Entities
{
    [NotMapped]
    public class LanguePiste 

    {
        public string code { get; set; }
        public  LanguePiste type { get; set; }
        public List<Film> Films { get; set; }

        public LanguePiste()
        {

        }
    }
}
