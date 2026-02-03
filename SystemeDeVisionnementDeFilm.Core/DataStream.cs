using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SystemeDeVisionnementDeFilm.Core
{
    public class DataStream
    {
        public string contenu { get; set; }

        public DataStream(string cont)
        {
            contenu = cont;
        }
    }
}
