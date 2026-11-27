using System.Collections.Generic;

namespace SAV.Models
{
    // Une ligne de la répartition des retours : un statut et le nombre de retours dans ce statut.
    // Exemple : Statut = "Remboursé", Nombre = 3
    public class StatutNombre
    {
        public string Statut { get; set; } = "";
        public int Nombre { get; set; }
    }

    // Tous les chiffres affichés dans la fenêtre de statistiques.
    public class Statistiques
    {
        public int NbCommandes { get; set; }        // nombre total de commandes
        public int NbRetours { get; set; }          // nombre total de retours demandés
        public double TauxRetour { get; set; }      // pourcentage de commandes retournées
        public double TotalRembourse { get; set; }  // somme des remboursements effectués, en euros
        public int TicketsOuverts { get; set; }     // tickets encore ouverts
        public int TicketsFermes { get; set; }      // tickets clôturés

        // Le nombre de retours pour chaque statut
        public List<StatutNombre> RetoursParStatut { get; set; } = new List<StatutNombre>();
    }
}