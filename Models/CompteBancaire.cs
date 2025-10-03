using System;
using System.Collections.Generic;

namespace BanqueBlazorApp.Models
{
    // Classe de base représentant un compte bancaire
    public class CompteBancaire
    {
        public string Numero { get; set; }
        public string Titulaire { get; set; }
        public double Solde { get; protected set; }
        public List<string> Transactions { get; }

        // Constructeur
        public CompteBancaire(string numero, string titulaire, double soldeInitial)
        {
            Numero = numero;
            Titulaire = titulaire;
            Solde = soldeInitial;
            Transactions = new List<string>();
        }

        // Déposer de l'argent sur le compte
        public void Deposer(double montant)
        {
            if (montant > 0)
            {
                Solde += montant;
                Transactions.Add($"{DateTime.Now:HH:mm:ss} - Dépôt: +{montant:F2}€ – Nouveau solde: {Solde:F2}€");
            }
        }

        // Retirer de l'argent du compte
        public string Retirer(double montant)
        {
            if (montant <= 0)
            {
                return "Montant invalide.";
            }

            if (montant <= Solde)
            {
                Solde -= montant;
                Transactions.Add($"{DateTime.Now:HH:mm:ss} - Retrait: -{montant:F2}€ – Nouveau solde: {Solde:F2}€");
                return "Retrait effectué avec succès.";
            }
            else
            {
                Transactions.Add($"{DateTime.Now:HH:mm:ss} - Tentative de retrait: -{montant:F2}€ – Solde insuffisant");
                return "Solde insuffisant pour le retrait.";
            }
        }
    }

    // Classe pour le compte courant
    public class CompteCourant : CompteBancaire
    {
        public CompteCourant(string numero, string titulaire, double soldeInitial)
            : base(numero, titulaire, soldeInitial)
        {
        }
    }

    // Classe pour le compte épargne
    public class CompteEpargne : CompteBancaire
    {
        public CompteEpargne(string numero, string titulaire, double soldeInitial)
            : base(numero, titulaire, soldeInitial)
        {
        }
    }
}