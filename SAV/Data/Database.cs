using Microsoft.Data.Sqlite;

namespace SAV.Data
{
    public static class Database
    {
        private const string CheminBase = @"C:\Users\mouss\SAV.db";

        public static SqliteConnection CreerConnexion()
        {
            var connexion = new SqliteConnection($"Data Source={CheminBase};");
            connexion.Open();

            using (var cmd = new SqliteCommand("PRAGMA foreign_keys = ON;", connexion))
            {
                cmd.ExecuteNonQuery();
            }

            return connexion;
        }
    }
}