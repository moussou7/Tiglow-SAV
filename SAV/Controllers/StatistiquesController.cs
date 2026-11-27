using System;
using Microsoft.Data.Sqlite;
using SAV.Data;
using SAV.Models;

namespace SAV.Controllers
{
    // Calcule les statistiques du SAV à partir de la base de données.
    public class StatistiquesController
    {
        // Renvoie tous les chiffres d'un coup.
        public Statistiques Obtenir()
        {
            var stats = new Statistiques();

            using (var connexion = Database.CreerConnexion())
            {
                // COUNT(*) compte les lignes d'une table
                stats.NbCommandes = Compter(connexion, "SELECT COUNT(*) FROM Commandes");
                stats.NbRetours = Compter(connexion, "SELECT COUNT(*) FROM Retour");

                // Taux de retour = retours / commandes x 100, arrondi à 1 décimale.
                // Si aucune commande n'existe, on évite la division par zéro.
                if (stats.NbCommandes > 0)
                    stats.TauxRetour = Math.Round(100.0 * stats.NbRetours / stats.NbCommandes, 1);

                // WHERE statut = ... : on ne compte que les tickets dans un état donné
                stats.TicketsOuverts = Compter(connexion, "SELECT COUNT(*) FROM Ticket WHERE statut = 'Ouvert'");
                stats.TicketsFermes = Compter(connexion, "SELECT COUNT(*) FROM Ticket WHERE statut = 'Fermé'");

                // SUM additionne les montants. COALESCE(..., 0) donne 0 s'il n'y a aucun remboursement
                // (sur une table vide, SUM renvoie "rien" au lieu de 0).
                using (var cmd = new SqliteCommand(
                    "SELECT COALESCE(SUM(montant), 0) FROM Remboursement WHERE statut = 'Effectué'", connexion))
                {
                    stats.TotalRembourse = Convert.ToDouble(cmd.ExecuteScalar());
                }

                // GROUP BY statut : regroupe les retours par statut, et COUNT(*) compte chaque groupe
                using (var cmd = new SqliteCommand(
                    "SELECT statut, COUNT(*) FROM Retour GROUP BY statut ORDER BY COUNT(*) DESC", connexion))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        stats.RetoursParStatut.Add(new StatutNombre
                        {
                            Statut = reader.GetString(0),
                            Nombre = reader.GetInt32(1)
                        });
                    }
                }
            }

            return stats;
        }

        // Méthode d'aide : exécute une requête qui renvoie un seul nombre.
        private int Compter(SqliteConnection connexion, string sql)
        {
            using (var cmd = new SqliteCommand(sql, connexion))
            {
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }
    }
}