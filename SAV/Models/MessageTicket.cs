using System;
using System.Collections.Generic;
using System.Text;

namespace SAV.Models
{
    // Représente un message d'une conversation dans un ticket.
    // Je l'ai appelé MessageTicket (et pas Message) car WinForms contient déjà
    // une classe nommée Message, ce qui créerait des confusions dans le code.
    public class MessageTicket
    {
        // Numéro unique du message (colonne id)
        public int Id { get; set; }

        // Le texte du message (colonne contenue dans la table Message)
        public string Contenu { get; set; } = "";

        // Date et heure d'envoi, par exemple "2026-11-17 14:30" (colonne dateEnvoie)
        public string DateEnvoi { get; set; } = "";

        // Numéro du ticket auquel appartient ce message (colonne id_ticket)
        public int IdTicket { get; set; }

        // Numéro de la personne qui a écrit le message (colonne id_expediteur)
        public int IdExpediteur { get; set; }

        // Nom de l'expéditeur pour l'affichage, avec "(SAV)" ajouté si c'est un admin.
        // Cette colonne n'existe pas dans la table : on la calcule avec un JOIN.
        public string NomExpediteur { get; set; } = "";
    }
}
