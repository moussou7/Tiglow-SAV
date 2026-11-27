using System;
using System.Collections.Generic;
using Microsoft.Data.Sqlite;
using SAV.Data;
using SAV.Models;

namespace SAV.Controllers
{
    // Contient toute la logique des tickets.
    public class TicketController
    {
        // Crée un nouveau ticket pour un client.
        // Renvoie "" si tout va bien, sinon le message d'erreur.
        public string Creer(int idClient, string sujet)
        {
            if (string.IsNullOrWhiteSpace(sujet))
                return "Le sujet est obligatoire.";

            using (var connexion = Database.CreerConnexion())
            {
                // Un nouveau ticket est toujours "Ouvert"
                string sql = @"INSERT INTO Ticket (sujet, dateCreation, statut, id_client)
                               VALUES (@sujet, @date, 'Ouvert', @idClient)";

                using (var cmd = new SqliteCommand(sql, connexion))
                {
                    cmd.Parameters.AddWithValue("@sujet", sujet.Trim());
                    cmd.Parameters.AddWithValue("@date", DateTime.Now.ToString("yyyy-MM-dd"));
                    cmd.Parameters.AddWithValue("@idClient", idClient);
                    cmd.ExecuteNonQuery();
                }
            }

            return "";
        }

        // Renvoie les tickets d'UN client, du plus récent au plus ancien.
        public List<Ticket> ObtenirParClient(int idClient)
        {
            var tickets = new List<Ticket>();

            using (var connexion = Database.CreerConnexion())
            {
                string sql = @"SELECT id, sujet, dateCreation, statut
                               FROM Ticket
                               WHERE id_client = @idClient
                               ORDER BY id DESC";

                using (var cmd = new SqliteCommand(sql, connexion))
                {
                    cmd.Parameters.AddWithValue("@idClient", idClient);

                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            tickets.Add(new Ticket
                            {
                                Id = reader.GetInt32(0),
                                Sujet = reader.GetString(1),
                                DateCreation = reader.GetString(2),
                                Statut = reader.GetString(3),
                                IdClient = idClient
                            });
                        }
                    }
                }
            }

            return tickets;
        }

        // Renvoie TOUS les tickets avec le nom du client : c'est la liste de l'admin.
        public List<TicketAdmin> ObtenirTous()
        {
            var tickets = new List<TicketAdmin>();

            using (var connexion = Database.CreerConnexion())
            {
                // JOIN Client : pour retrouver le nom du client à partir de id_client.
                // ORDER BY CASE : les tickets ouverts d'abord, puis les fermés.
                string sql = @"SELECT t.id, t.sujet, t.dateCreation, t.statut, t.id_client,
                                      c.prenom || ' ' || c.nom
                               FROM Ticket t
                               JOIN Client c ON c.id = t.id_client
                               ORDER BY CASE t.statut WHEN 'Ouvert' THEN 0 ELSE 1 END, t.id DESC";

                using (var cmd = new SqliteCommand(sql, connexion))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        tickets.Add(new TicketAdmin
                        {
                            Id = reader.GetInt32(0),
                            Sujet = reader.GetString(1),
                            DateCreation = reader.GetString(2),
                            Statut = reader.GetString(3),
                            IdClient = reader.GetInt32(4),
                            NomClient = reader.GetString(5)
                        });
                    }
                }
            }

            return tickets;
        }

        // Clôture un ticket : "Ouvert" devient "Fermé".
        // Renvoie "" si tout va bien, sinon le message d'erreur.
        public string Fermer(int idTicket)
        {
            using (var connexion = Database.CreerConnexion())
            {
                object? resultat;
                using (var cmd = new SqliteCommand("SELECT statut FROM Ticket WHERE id = @id", connexion))
                {
                    cmd.Parameters.AddWithValue("@id", idTicket);
                    resultat = cmd.ExecuteScalar();
                }

                if (resultat == null)
                    return "Ticket introuvable.";

                if ((resultat.ToString() ?? "") != "Ouvert")
                    return "Ce ticket est déjà fermé.";

                using (var cmd = new SqliteCommand("UPDATE Ticket SET statut = 'Fermé' WHERE id = @id", connexion))
                {
                    cmd.Parameters.AddWithValue("@id", idTicket);
                    cmd.ExecuteNonQuery();
                }
            }

            return "";
        }
    }
}