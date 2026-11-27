using System.Text;
using SAV.Controllers;
using SAV.Models;
namespace SAV
{
    public partial class FormConversation : Form
    {
        // La personne connectée (client ou admin) : c'est elle qui écrit les messages
        private readonly Client _utilisateur;

        // Le ticket dont on affiche la conversation
        private readonly Ticket _ticket;

        // Le contrôleur qui parle à la base de données pour les messages
        private readonly MessageController _controller = new MessageController();

        // Le constructeur reçoit la personne connectée et le ticket à ouvrir
        public FormConversation(Client utilisateur, Ticket ticket)
        {
            InitializeComponent();   // construit les contrôles dessinés dans le concepteur
            _utilisateur = utilisateur;
            _ticket = ticket;

            // Titre de la fenêtre : numéro, sujet et statut du ticket
            lblSujet.Text = $"Ticket n°{ticket.Id} - {ticket.Sujet} ({ticket.Statut})";

            // On affiche les messages dès l'ouverture
            ChargerMessages();
        }

        // Reconstruit tout le texte de la conversation à partir de la base
        private void ChargerMessages()
        {
            var messages = _controller.ObtenirParTicket(_ticket.Id);

            // StringBuilder : outil pour assembler un long texte morceau par morceau
            var texte = new StringBuilder();

            foreach (var m in messages)
            {
                // Une ligne d'en-tête : [date heure] Nom :
                texte.AppendLine($"[{m.DateEnvoi}] {m.NomExpediteur} :");

                // Puis le message, suivi d'une ligne vide pour aérer
                texte.AppendLine(m.Contenu);
                texte.AppendLine();
            }

            txtConversation.Text = texte.ToString();

            // On place le curseur à la fin pour voir le message le plus récent
            txtConversation.SelectionStart = txtConversation.Text.Length;
            txtConversation.ScrollToCaret();
        }

        // Méthode créée par le double-clic sur le bouton : on remplit seulement l'intérieur
        private void btnEnvoyer_Click(object sender, EventArgs e)
        {
            // On demande au contrôleur d'enregistrer le message
            string erreur = _controller.Envoyer(_ticket.Id, _utilisateur, txtNouveauMessage.Text);

            // Un texte non vide veut dire erreur : on l'affiche et on s'arrête
            if (erreur != "")
            {
                MessageBox.Show(erreur, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Succès : on vide le champ et on rafraîchit la conversation
            txtNouveauMessage.Text = "";
            ChargerMessages();
        }
    }
}
