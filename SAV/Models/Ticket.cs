using System;
using System.Collections.Generic;
using System.Text;

namespace SAV.Models
{
    // Représente une ligne de la table Ticket :
    // une demande d'aide ou une question envoyée par un client au SAV.
    public class Ticket
    {
        // Numéro unique du ticket (colonne id)
        public int Id { get; set; }

        // Titre court du ticket, par exemple "Commande non reçue" (colonne sujet)
        public string Sujet { get; set; } = "";

        // Date de création au format texte "2026-11-16" (colonne dateCreation)
        public string DateCreation { get; set; } = "";

        // État du ticket : "Ouvert" ou "Fermé" (colonne statut)
        public string Statut { get; set; } = "";

        // Numéro du client qui a créé le ticket (colonne id_client)
        public int IdClient { get; set; }
    }
}
