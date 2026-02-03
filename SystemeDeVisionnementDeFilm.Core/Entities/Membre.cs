using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SystemeDeVisionnementDeFilm.SharedKernel;
using SystemeDeVisionnementDeFilm.SharedKernel.Interfaces;

namespace SystemeDeVisionnementDeFilm.Core.Entities
{
    public class Membre : Utilisateur
    {
        public string numero { get; set; }
        public string nom { get; set; }
        public string prenom { get; set; }
        public string adresse { get; set; }
        public int telephone { get; set; }
        public string adresseCourriel { get; set; }
        public bool accepterNotification { get; set; }

        public string languePrefere { get; set; }
        public Compte Compte { get; set; }

        public List<Categorie> Categorie { get; set; }
        public Membre() { }
        public Membre(string numero, string nom, string prenom, string adresse, int telephone, string adresseCourriel, bool accepterNotification, string nomUsager, string motDePasse, string languePrefere, Compte compte, List<Categorie> categorie) : base(nomUsager, motDePasse)
        {
            this.numero = numero;
            this.nom = nom;
            this.prenom = prenom;
            this.adresse = adresse;
            this.telephone = telephone;
            this.adresseCourriel = adresseCourriel;
            this.accepterNotification = accepterNotification;
            this.languePrefere = languePrefere;
            Compte = compte;

            Categorie = categorie;
        }

        public override Utilisateur ValiderInfoConnexion(string nomusager, string motDePasse)
        {
            // Use nomUsager (from base) rather than last name 'nom'
            if (this.nomUsager == nomusager && this.motDePasse == motDePasse)
            {
                return this; // Connexion réussie
            }

            return null; // Échec de connexion
        }

    }

}