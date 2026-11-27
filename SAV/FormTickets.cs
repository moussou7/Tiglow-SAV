using SAV.Controllers;
using SAV.Models;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace SAV
{
    public partial class FormTickets : Form
    {
        // Le client connecté : on le garde pour savoir à qui appartiennent les tickets
        private readonly Client _client;

        // Le contrôleur qui parle à la base de données
        private readonly TicketController _controller = new TicketController();

        // Le constructeur reçoit le client connecté quand on ouvre la fenêtre
        public FormTickets(Client client)
        {
            InitializeComponent();   // construit les contrôles dessinés dans le concepteur
            _client = client;        // on mémorise le client
            ChargerTickets();        // on remplit le tableau dès l'ouverture
        }

        // Remplit le tableau avec les tickets du client connecté
        private void ChargerTickets()
        {
            // DataSource : le tableau crée une colonne par propriété de Ticket
            dgvTickets.DataSource = _controller.ObtenirParClient(_client.Id);

            // Le client peut regarder le tableau, mais pas le modifier
            dgvTickets.ReadOnly = true;
            dgvTickets.AllowUserToAddRows = false;
            dgvTickets.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            // Titres de colonnes lisibles
            dgvTickets.Columns["Id"]!.HeaderText = "N° ticket";
            dgvTickets.Columns["Sujet"]!.HeaderText = "Sujet";
            dgvTickets.Columns["DateCreation"]!.HeaderText = "Date";
            dgvTickets.Columns["Statut"]!.HeaderText = "Statut";

            // Le numéro du client n'a aucun intérêt à l'écran : on le cache
            dgvTickets.Columns["IdClient"]!.Visible = false;
        }

        // Méthode créée par le double-clic sur le bouton : on remplit seulement l'intérieur

        // Méthode vide : le Designer relie le label à ce nom, il doit donc exister.
        private void label1_Click(object sender, EventArgs e)
        {
        }

        private void btnOuvrirTicket_Click(object sender, EventArgs e)
        {
            // On récupère le ticket de la ligne sélectionnée dans le tableau
            var ticket = dgvTickets.CurrentRow?.DataBoundItem as Ticket;

            // Si aucune ligne n'est sélectionnée (tableau vide), on prévient et on s'arrête
            if (ticket == null)
            {
                MessageBox.Show("Sélectionnez d'abord un ticket dans le tableau.", "Information",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // On ouvre la conversation, en lui passant la personne connectée et le ticket.
            // ShowDialog : cette fenêtre attend la fermeture de la conversation.
            var fenetre = new FormConversation(_client, ticket);
            fenetre.ShowDialog();

            // Au retour, on rafraîchit la liste au cas où le statut aurait changé
            ChargerTickets();
        }

        private void btnCreerTicket_Click_1(object sender, EventArgs e)
        {
            // On demande au contrôleur de créer le ticket avec le sujet tapé dans le champ
            string erreur = _controller.Creer(_client.Id, txtSujet.Text);

            // Un texte non vide veut dire erreur : on l'affiche et on s'arrête
            if (erreur != "")
            {
                MessageBox.Show(erreur, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Succès : on confirme, on vide le champ et on rafraîchit le tableau
            MessageBox.Show("Votre ticket a bien été créé.", "Ticket créé");
            txtSujet.Text = "";
            ChargerTickets();
        }
    }
}
