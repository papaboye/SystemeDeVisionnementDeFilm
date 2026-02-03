using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SystemeDeVisionnementDeFilm.SharedKernel;
using SystemeDeVisionnementDeFilm.SharedKernel.Interfaces;

namespace SystemeDeVisionnementDeFilm.Core.Entities
{
    public class AbonnementPlan : BaseEntity, IAggregateRoot
    {
        public string numero {  get; set; }
        public string nom { get; set; }
        public double prixMensuel { get; set; }
        public int limiteAppareil { get; set; }
        public AbonnementPlan() { }
        public AbonnementPlan(string numero, string nom, double prixMensuel, int limiteAppareil)
        {
            this.numero = numero;
            this.nom = nom;
            this.prixMensuel = prixMensuel;
            this.limiteAppareil = limiteAppareil;
        }
    }
}
