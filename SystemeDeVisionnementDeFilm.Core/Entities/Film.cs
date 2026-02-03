using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SystemeDeVisionnementDeFilm.SharedKernel;
using SystemeDeVisionnementDeFilm.SharedKernel.Interfaces;

namespace SystemeDeVisionnementDeFilm.Core.Entities
{
    public class Film : BaseEntity, IAggregateRoot
    {
        public string numero {  get; set; }
        public string titre { get; set; }
        public string synopsis { get; set; }
        public int anneeSortie { get; set; }
        public int duree { get; set; }
        public double prixm {  get; set; }
        public string motsCles { get; set; }
        public StatuDisponible statut {  get; set; }
        public List<Personne> Personne {  get; set; }
        public List<BandeAnnonce> BandeAnnonces { get; set; }
        public List<Categorie> Categorie { get; set; }
       
        public Film() { }
        public Film(string numero, string titre, string synopsis, int duree, double prixm, string motsCles, StatuDisponible statut)
        {
            this.numero = numero;
            this.titre = titre;
            this.synopsis = synopsis;
            this.duree = duree;
            this.prixm = prixm;
            this.motsCles = motsCles;
            this.statut = statut;
            this.anneeSortie = anneeSortie;


        }
        /*public DataStream Visionner()
        {
            // Retourne un flux fictif pour l'exemple
            return new DataStream( cont //$"Flux du film : {Titre}");
        }*/
    }
}
