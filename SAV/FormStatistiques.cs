using System;
using System.Text;
using SAV.Controllers;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace SAV
{
    public partial class FormStatistiques : Form
    {
        public FormStatistiques()
        {
            InitializeComponent();   // construit les contrôles dessinés dans le concepteur

            // On demande tous les chiffres au contrôleur
            var s = new StatistiquesController().Obtenir();

            // StringBuilder : outil pour assembler un long texte ligne par ligne
            var texte = new StringBuilder();

            texte.AppendLine("STATISTIQUES DU SAV");
            texte.AppendLine();

            texte.AppendLine("Commandes");
            texte.AppendLine($"  Nombre de commandes : {s.NbCommandes}");
            texte.AppendLine($"  Nombre de retours : {s.NbRetours}");
            texte.AppendLine($"  Taux de retour : {s.TauxRetour} %");
            texte.AppendLine();

            texte.AppendLine("Retours par statut");
            foreach (var ligne in s.RetoursParStatut)
            {
                texte.AppendLine($"  {ligne.Statut} : {ligne.Nombre}");
            }
            texte.AppendLine();

            texte.AppendLine("Remboursements");
            // "0.00" : toujours deux chiffres après la virgule
            texte.AppendLine($"  Total remboursé : {s.TotalRembourse.ToString("0.00")} €");
            texte.AppendLine();

            texte.AppendLine("Tickets de support");
            texte.AppendLine($"  Ouverts : {s.TicketsOuverts}");
            texte.AppendLine($"  Fermés : {s.TicketsFermes}");

            // On affiche tout le texte dans la zone
            txtStats.Text = texte.ToString();
        }
    }
}
