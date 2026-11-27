using System;
using System.Collections.Generic;
using Microsoft.Data.Sqlite;
using SAV.Data;
using SAV.Models;

namespace SAV.Controllers
{
    // Contient la logique des messages : envoyer un message dans un ticket,
    // et récupérer toute la conversation d'un ticket.
    public class MessageController
    {
        // Envoie un message dans un ticket.
        // Renvoie "" si tout s'est bien passé, sinon le message d'erreur à afficher.
        public string Envoyer(int idTicket, Client expediteur, string contenu)
        {
            // Règle 1 : le message ne doit pas être vide
            if (string.IsNullOrWhiteSpace(contenu))
                return "Le message est obligatoire.";

            using (var connexion = Database.CreerConnexion())
            {
                // On lit le statut du ticket et le client à qui il appartient
                string statut;
                int idClientTicket;

                using (var cmd = new SqliteCommand(
                    "SELECT statut, id_client FROM Ticket WHERE id = @id", connexion))
                {
                    cmd.Parameters.AddWithValue("@id", idTicket);

                    using (var reader = cmd.ExecuteReader())
                    {
                        // Read() renvoie false si aucun ticket ne porte ce numéro
                        if (!reader.Read())
                            return "Ticket introuvable.";

                        statut = reader.GetString(0);
                        idClientTicket = reader.GetInt32(1);
                    }
                }

                // Règle 2 : un client ne peut écrire que dans ses propres tickets.
                // Un admin peut écrire dans tous les tickets.
                if (!expediteur.EstAdmin && idClientTicket != expediteur.Id)
                    return "Ce ticket ne vous appartient pas.";

                // Règle 3 : on ne peut plus écrire dans un ticket fermé
                if (statut != "Ouvert")
                    return "Ce ticket est fermé : vous ne pouvez plus y écrire.";

                // Tout est bon : on enregistre le message.
                // La date contient aussi l'heure pour que la conversation soit lisible.
                string sql = @"INSERT INTO Message (contenue, dateEnvoie, id_ticket, id_expediteur)
                               VALUES (@contenu, @date, @idTicket, @idExpediteur)";

                using (var cmd = new SqliteCommand(sql, connexion))
                {
                    cmd.Parameters.AddWithValue("@contenu", contenu.Trim());
                    cmd.Parameters.AddWithValue("@date", DateTime.Now.ToString("yyyy-MM-dd HH:mm"));
                    cmd.Parameters.AddWithValue("@idTicket", idTicket);
                    cmd.Parameters.AddWithValue("@idExpediteur", expediteur.Id);
                    cmd.ExecuteNonQuery();
                }
            }

            return "";
        }

        // Renvoie tous les messages d'un ticket, du plus ancien au plus récent
        // (l'ordre naturel d'une conversation).
        public List<MessageTicket> ObtenirParTicket(int idTicket)
        {
            var messages = new List<MessageTicket>();

            using (var connexion = Database.CreerConnexion())
            {
                // JOIN Client : pour retrouver le prénom et le nom de l'expéditeur.
                // La sous-requête compte 1 si l'expéditeur est dans la table Admin, sinon 0.
                string sql = @"SELECT m.id, m.contenue, m.dateEnvoie, m.id_ticket, m.id_expediteur,
                                      c.prenom || ' ' || c.nom,
                                      (SELECT COUNT(*) FROM Admin WHERE Admin.id = c.id)
                               FROM Message m
                               JOIN Client c ON c.id = m.id_expediteur
                               WHERE m.id_ticket = @idTicket
                               ORDER BY m.id ASC";

                using (var cmd = new SqliteCommand(sql, connexion))
                {
                    cmd.Parameters.AddWithValue("@idTicket", idTicket);

                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            // Si l'expéditeur est admin, on ajoute "(SAV)" derrière son nom
                            string nom = reader.GetString(5);
                            if (reader.GetInt32(6) > 0)
                                nom += " (SAV)";

                            messages.Add(new MessageTicket
                            {
                                Id = reader.GetInt32(0),
                                Contenu = reader.GetString(1),
                                DateEnvoi = reader.GetString(2),
                                IdTicket = reader.GetInt32(3),
                                IdExpediteur = reader.GetInt32(4),
                                NomExpediteur = nom
                            });
                        }
                    }
                }
            }

            return messages;
        }
    }
}