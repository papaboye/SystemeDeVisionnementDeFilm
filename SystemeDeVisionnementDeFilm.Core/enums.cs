using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SystemeDeVisionnementDeFilm.Core
{
    public enum TypePiste { Audio = 0, SousTitre = 1 };
    public enum TypeRole { Auteur =0, Realisateur =1, Producteur=2, MaisonProduction=3};
    public enum TypePersonne { Physique=0, Morale=1};
    public enum StatuDisponible { Disponible=0, Retire=1, Prochainement=2};
    public enum ModeAcces { Abonnement=0, A_l_Unite=1  };
}
