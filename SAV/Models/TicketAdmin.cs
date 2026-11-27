namespace SAV.Models
{
    // Un ticket tel que l'admin le voit dans sa liste :
    // c'est un Ticket auquel on ajoute le nom du client qui l'a créé.
    public class TicketAdmin
    {
        public int Id { get; set; }                     // numéro du ticket
        public string Sujet { get; set; } = "";         // sujet du ticket
        public string DateCreation { get; set; } = "";  // date de création
        public string Statut { get; set; } = "";        // "Ouvert" ou "Fermé"
        public int IdClient { get; set; }               // numéro du client
        public string NomClient { get; set; } = "";     // prénom + nom, calculé avec un JOIN
    }
}