using Microsoft.Data.Sqlite;
using SAV.Data;
using SAV.Models;
using System;
using System.Collections.Generic;

namespace SAV.Controllers
{
    public class RetourController
    {
        public string Creer(int idClient, int idCommande, string motif)
        {
            if (string.IsNullOrWhiteSpace(motif))
                return "Le motif est obligatoire.";

            using (var connexion = Database.CreerConnexion())
            {
                // 1. La commande existe-t-elle, et appartient-elle à ce client ?
                string statut;
                using (var cmd = new SqliteCommand(
                    "SELECT statut FROM Commandes WHERE id = @idCommande AND id_client = @idClient", connexion))
                {
                    cmd.Parameters.AddWithValue("@idCommande", idCommande);
                    cmd.Parameters.AddWithValue("@idClient", idClient);
                    object? resultat = cmd.ExecuteScalar();

                    if (resultat == null)
                        return "Commande introuvable.";

                    statut = resultat.ToString() ?? "";
                }

                // 2. Est-elle livrée ?
                if (statut != "Livrée")
                    return "Seules les commandes livrées peuvent faire l'objet d'un retour.";

                // 3. Y a-t-il déjà un retour pour cette commande ?
                using (var cmd = new SqliteCommand(
                    "SELECT COUNT(*) FROM Retour WHERE id_commande = @idCommande", connexion))
                {
                    cmd.Parameters.AddWithValue("@idCommande", idCommande);
                    int nb = Convert.ToInt32(cmd.ExecuteScalar());

                    if (nb > 0)
                        return "Un retour existe déjà pour cette commande.";
                }

                // 4. Tout est bon : on crée le retour
                string sql = @"INSERT INTO Retour (dateCreation, motif, statut, id_commande)
                               VALUES (@date, @motif, 'Demandé', @idCommande)";

                using (var cmd = new SqliteCommand(sql, connexion))
                {
                    cmd.Parameters.AddWithValue("@date", DateTime.Now.ToString("yyyy-MM-dd"));
                    cmd.Parameters.AddWithValue("@motif", motif.Trim());
                    cmd.Parameters.AddWithValue("@idCommande", idCommande);
                    cmd.ExecuteNonQuery();
                }
            }

            return "";
        }

        public List<RetourAdmin> ObtenirTous()
        {
            var liste = new List<RetourAdmin>();

            using (var connexion = Database.CreerConnexion())
            {
                string sql = @"SELECT r.id, r.dateCreation, c.prenom || ' ' || c.nom,
                              r.id_commande, r.motif, r.statut
                       FROM Retour r
                       JOIN Commandes co ON co.id = r.id_commande
                       JOIN Client c ON c.id = co.id_client
                       ORDER BY r.id DESC";

                using (var cmd = new SqliteCommand(sql, connexion))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        liste.Add(new RetourAdmin
                        {
                            Id = reader.GetInt32(0),
                            DateCreation = reader.GetString(1),
                            NomClient = reader.GetString(2),
                            IdCommande = reader.GetInt32(3),
                            Motif = reader.GetString(4),
                            Statut = reader.GetString(5)
                        });
                    }
                }
            }

            return liste;

        }
        public List<RetourAdmin> ObtenirParClient(int idClient)
        {
            var liste = new List<RetourAdmin>();

            using (var connexion = Database.CreerConnexion())
            {
                string sql = @"SELECT r.id, r.dateCreation, c.prenom || ' ' || c.nom,
                              r.id_commande, r.motif, r.statut
                       FROM Retour r
                       JOIN Commandes co ON co.id = r.id_commande
                       JOIN Client c ON c.id = co.id_client
                       WHERE co.id_client = @idClient
                       ORDER BY r.id DESC";

                using (var cmd = new SqliteCommand(sql, connexion))
                {
                    cmd.Parameters.AddWithValue("@idClient", idClient);

                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            liste.Add(new RetourAdmin
                            {
                                Id = reader.GetInt32(0),
                                DateCreation = reader.GetString(1),
                                NomClient = reader.GetString(2),
                                IdCommande = reader.GetInt32(3),
                                Motif = reader.GetString(4),
                                Statut = reader.GetString(5)
                            });
                        }
                    }
                }
            }

            return liste;
        }
        public string Traiter(int idRetour, int idAdmin, bool accepter)
        {
            using (var connexion = Database.CreerConnexion())
            {
                object? resultat;
                using (var cmd = new SqliteCommand("SELECT statut FROM Retour WHERE id = @id", connexion))
                {
                    cmd.Parameters.AddWithValue("@id", idRetour);
                    resultat = cmd.ExecuteScalar();
                }

                if (resultat == null)
                    return "Retour introuvable.";

                if ((resultat.ToString() ?? "") != "Demandé")
                    return "Cette demande a déjà été traitée.";

                string sql = "UPDATE Retour SET statut = @statut, id_admin = @idAdmin WHERE id = @id";
                using (var cmd = new SqliteCommand(sql, connexion))
                {
                    cmd.Parameters.AddWithValue("@statut", accepter ? "Accepté" : "Refusé");
                    cmd.Parameters.AddWithValue("@idAdmin", idAdmin);
                    cmd.Parameters.AddWithValue("@id", idRetour);
                    cmd.ExecuteNonQuery();
                }

                if (accepter)
                {
                    using (var cmd = new SqliteCommand(
                        "INSERT INTO Etiquette (dateGeneration, id_retour) VALUES (@date, @id)", connexion))
                    {
                        cmd.Parameters.AddWithValue("@date", DateTime.Now.ToString("yyyy-MM-dd"));
                        cmd.Parameters.AddWithValue("@id", idRetour);
                        cmd.ExecuteNonQuery();
                    }
                }
            }

            return "";
        }

        public string Rembourser(int idRetour)
        {
            using (var connexion = Database.CreerConnexion())
            {
                // 1. Le retour existe-t-il, et est-il accepté ?
                string statut;
                int idCommande;
                using (var cmd = new SqliteCommand(
                    "SELECT statut, id_commande FROM Retour WHERE id = @id", connexion))
                {
                    cmd.Parameters.AddWithValue("@id", idRetour);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (!reader.Read())
                            return "Retour introuvable.";

                        statut = reader.GetString(0);
                        idCommande = reader.GetInt32(1);
                    }
                }

                if (statut == "Remboursé")
                    return "Ce retour a déjà été remboursé.";

                if (statut != "Reçu")
                    return "Le produit doit d'abord être reçu et vérifié avant le remboursement.";

                // 2. Quel est le montant de la commande ?
                double montant;
                using (var cmd = new SqliteCommand(
                    "SELECT montantTotal FROM Commandes WHERE id = @idCommande", connexion))
                {
                    cmd.Parameters.AddWithValue("@idCommande", idCommande);
                    montant = Convert.ToDouble(cmd.ExecuteScalar());
                }

                // 3. On crée le remboursement
                string sql = @"INSERT INTO Remboursement (montant, dateTraitement, statut, id_retour)
                       VALUES (@montant, @date, 'Effectué', @idRetour)";
                using (var cmd = new SqliteCommand(sql, connexion))
                {
                    cmd.Parameters.AddWithValue("@montant", montant);
                    cmd.Parameters.AddWithValue("@date", DateTime.Now.ToString("yyyy-MM-dd"));
                    cmd.Parameters.AddWithValue("@idRetour", idRetour);
                    cmd.ExecuteNonQuery();
                }

                // 4. Le retour passe à « Remboursé »
                using (var cmd = new SqliteCommand(
                    "UPDATE Retour SET statut = 'Remboursé' WHERE id = @id", connexion))
                {
                    cmd.Parameters.AddWithValue("@id", idRetour);
                    cmd.ExecuteNonQuery();
                }
            }

            return "";
        }

        public string MarquerRecu(int idRetour)
        {
            return ChangerStatut(idRetour, "Accepté", "Reçu",
                "Seul un retour accepté peut être marqué comme reçu.");
        }

        public string RefuserRemboursement(int idRetour)
        {
            return ChangerStatut(idRetour, "Reçu", "Remboursement refusé",
                "Seul un retour reçu peut voir son remboursement refusé.");
        }

        private string ChangerStatut(int idRetour, string statutAttendu, string nouveauStatut, string messageErreur)
        {
            using (var connexion = Database.CreerConnexion())
            {
                object? resultat;
                using (var cmd = new SqliteCommand("SELECT statut FROM Retour WHERE id = @id", connexion))
                {
                    cmd.Parameters.AddWithValue("@id", idRetour);
                    resultat = cmd.ExecuteScalar();
                }

                if (resultat == null)
                    return "Retour introuvable.";

                if ((resultat.ToString() ?? "") != statutAttendu)
                    return messageErreur;

                using (var cmd = new SqliteCommand("UPDATE Retour SET statut = @statut WHERE id = @id", connexion))
                {
                    cmd.Parameters.AddWithValue("@statut", nouveauStatut);
                    cmd.Parameters.AddWithValue("@id", idRetour);
                    cmd.ExecuteNonQuery();
                }
            }

            return "";
        }
    }
}