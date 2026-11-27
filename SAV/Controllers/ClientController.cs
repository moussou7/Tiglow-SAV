using System;
using Microsoft.Data.Sqlite;
using SAV.Data;
using SAV.Models;

namespace SAV.Controllers
{
    // Logique des comptes : connexion et inscription.
    public class ClientController
    {
        // Vérifie l'email et le mot de passe.
        // Renvoie le client connecté, ou null si les identifiants sont faux.
        public Client? Connexion(string email, string motDePasse)
        {
            using (var connexion = Database.CreerConnexion())
            {
                Client? client = null;
                string motDePasseStocke = "";

                // 1. On cherche le client par son email SEULEMENT.
                // On ne peut plus comparer le mot de passe en SQL, car la base contient une empreinte.
                string sql = @"SELECT c.id, c.nom, c.prenom, c.telephone, c.motDePasse,
                                      (SELECT COUNT(*) FROM Admin WHERE Admin.id = c.id)
                               FROM Client c
                               WHERE c.email = @email";

                using (var cmd = new SqliteCommand(sql, connexion))
                {
                    cmd.Parameters.AddWithValue("@email", email);

                    using (var reader = cmd.ExecuteReader())
                    {
                        // Aucun compte avec cet email : connexion refusée
                        if (!reader.Read())
                            return null;

                        client = new Client
                        {
                            Id = reader.GetInt32(0),
                            Nom = reader.GetString(1),
                            Prenom = reader.GetString(2),
                            Telephone = reader.IsDBNull(3) ? "" : reader.GetString(3),
                            Email = email,
                            EstAdmin = reader.GetInt32(5) > 0
                        };

                        motDePasseStocke = reader.GetString(4);
                    }
                }

                // 2. On vérifie le mot de passe
                bool correct;

                if (motDePasseStocke.StartsWith("$2"))
                {
                    // Cas normal : la base contient une empreinte BCrypt (elle commence par $2).
                    // Verify hache le mot de passe tapé et le compare à l'empreinte.
                    correct = BCrypt.Net.BCrypt.Verify(motDePasse, motDePasseStocke);
                }
                else
                {
                    // Ancien compte encore en clair (comme admin@sav.com avec "1234").
                    correct = motDePasseStocke == motDePasse;

                    // Si c'est le bon mot de passe, on en profite pour le remplacer par son empreinte :
                    // le compte est "mis à niveau" automatiquement à sa première connexion.
                    if (correct)
                    {
                        using (var maj = new SqliteCommand(
                            "UPDATE Client SET motDePasse = @hash WHERE id = @id", connexion))
                        {
                            maj.Parameters.AddWithValue("@hash", BCrypt.Net.BCrypt.HashPassword(motDePasse));
                            maj.Parameters.AddWithValue("@id", client.Id);
                            maj.ExecuteNonQuery();
                        }
                    }
                }

                return correct ? client : null;
            }
        }

        // Crée un nouveau compte client.
        // Renvoie "" si tout va bien, sinon le message d'erreur à afficher.
        public string Inscrire(string nom, string prenom, string email, string motDePasse, string telephone)
        {
            if (nom == "" || prenom == "" || email == "" || motDePasse == "")
                return "Tous les champs sont obligatoires, sauf le téléphone.";

            using (var connexion = Database.CreerConnexion())
            {
                // L'email doit être unique
                using (var verif = new SqliteCommand("SELECT COUNT(*) FROM Client WHERE email = @email", connexion))
                {
                    verif.Parameters.AddWithValue("@email", email);
                    if (Convert.ToInt32(verif.ExecuteScalar()) > 0)
                        return "Cet email est déjà utilisé.";
                }

                string sql = @"INSERT INTO Client (nom, prenom, email, motDePasse, telephone)
                               VALUES (@nom, @prenom, @email, @mdp, @tel)";

                using (var cmd = new SqliteCommand(sql, connexion))
                {
                    cmd.Parameters.AddWithValue("@nom", nom);
                    cmd.Parameters.AddWithValue("@prenom", prenom);
                    cmd.Parameters.AddWithValue("@email", email);

                    // On enregistre l'EMPREINTE du mot de passe, jamais le mot de passe lui-même
                    cmd.Parameters.AddWithValue("@mdp", BCrypt.Net.BCrypt.HashPassword(motDePasse));

                    // Téléphone vide : on écrit une valeur vide (NULL) dans la base
                    cmd.Parameters.AddWithValue("@tel", string.IsNullOrWhiteSpace(telephone) ? DBNull.Value : (object)telephone);
                  cmd.ExecuteNonQuery();
                }
            }

            return "";
        }
    }
}