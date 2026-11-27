using System.Collections.Generic;
using Microsoft.Data.Sqlite;
using SAV.Data;
using SAV.Models;

namespace SAV.Controllers
{
    public class CommandeController
    {
        public List<Commande> ObtenirParClient(int idClient)
        {
            var commandes = new List<Commande>();

            using (var connexion = Database.CreerConnexion())
            {
                string sql = @"SELECT id, dateDeCommandes, statut, montantTotal
                               FROM Commandes
                               WHERE id_client = @idClient
                               ORDER BY dateDeCommandes DESC";

                using (var cmd = new SqliteCommand(sql, connexion))
                {
                    cmd.Parameters.AddWithValue("@idClient", idClient);

                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            commandes.Add(new Commande
                            {
                                Id = reader.GetInt32(0),
                                Date = reader.GetString(1),
                                Statut = reader.GetString(2),
                                MontantTotal = reader.GetDouble(3),
                                IdClient = idClient
                            });
                        }
                    }
                }
            }

            return commandes;
        }
    }
}