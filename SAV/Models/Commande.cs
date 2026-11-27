using System;
using System.Collections.Generic;
using System.Text;

namespace SAV.Models
{
    public class Commande
    {
        public int Id { get; set; }
        public string Date { get; set; } = "";
        public string Statut { get; set; } = "";
        public double MontantTotal { get; set; }
        public int IdClient { get; set; }
    }
}