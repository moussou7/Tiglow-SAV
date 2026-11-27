namespace SAV.Models
{
    public class RetourAdmin
    {
        public int Id { get; set; }
        public string DateCreation { get; set; } = "";
        public string Motif { get; set; } = "";
        public string Statut { get; set; } = "";
        public int IdCommande { get; set; }
        public int? IdAdmin { get; set; }
        public string NomClient { get; internal set; }
    }
}
