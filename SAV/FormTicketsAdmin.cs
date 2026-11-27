using System;
using System.Windows.Forms;
using SAV.Controllers;
using SAV.Models;

namespace SAV
{
    public partial class FormTicketsAdmin : Form
    {
        // L'admin connecté : c'est lui qui répondra dans les conversations
        private readonly Client _admin;

        // Le contrôleur qui parle à la base pour les tickets
        private readonly TicketController _controller = new TicketController();

        // Le constructeur reçoit l'admin connecté
        public FormTicketsAdmin(Client admin)
        {
            InitializeComponent();   // construit les contrôles dessinés dans le concepteur
            _admin = admin;
            ChargerTickets();        // on remplit le tableau dès l'ouverture
        }

        // Remplit le tableau avec TOUS les tickets (ouverts en premier)
        private void ChargerTickets()
        {
            dgvTickets.DataSource = _controller.ObtenirTous();
            dgvTickets.ReadOnly = true;
            dgvTickets.AllowUserToAddRows = false;
            dgvTickets.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            dgvTickets.Columns["Id"]!.HeaderText = "N° ticket";
            dgvTickets.Columns["Sujet"]!.HeaderText = "Sujet";
            dgvTickets.Columns["DateCreation"]!.HeaderText = "Date";
            dgvTickets.Columns["Statut"]!.HeaderText = "Statut";
            dgvTickets.Columns["NomClient"]!.HeaderText = "Client";
            dgvTickets.Columns["IdClient"]!.Visible = false;   // inutile à l'écran
        }

        // Renvoie le ticket de la ligne sélectionnée, ou null si aucune
        private TicketAdmin? TicketSelectionne()
        {
            return dgvTickets.CurrentRow?.DataBoundItem as TicketAdmin;
        }

        // Bouton « Ouvrir le ticket »
        private void btnOuvrir_Click(object sender, EventArgs e)
        {
            var t = TicketSelectionne();
            if (t == null)
            {
                MessageBox.Show("Sélectionnez d'abord un ticket dans le tableau.", "Information",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // FormConversation attend un Ticket : on le construit à partir du TicketAdmin
            var ticket = new Ticket
            {
                Id = t.Id,
                Sujet = t.Sujet,
                DateCreation = t.DateCreation,
                Statut = t.Statut,
                IdClient = t.IdClient
            };

            // Même conversation que le client, mais l'admin est l'utilisateur
            var fenetre = new FormConversation(_admin, ticket);
            fenetre.ShowDialog();
            ChargerTickets();   // on rafraîchit au retour
        }

        // Bouton « Clôturer le ticket »
        private void btnCloturer_Click(object sender, EventArgs e)
        {
            var t = TicketSelectionne();
            if (t == null)
            {
                MessageBox.Show("Sélectionnez d'abord un ticket dans le tableau.", "Information",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string erreur = _controller.Fermer(t.Id);
            if (erreur != "")
            {
                MessageBox.Show(erreur, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            MessageBox.Show("Le ticket a été clôturé.", "Ticket clôturé");
            ChargerTickets();
        }

        // Méthode vide, au cas où le Designer y fait référence (double-clic sur la fenêtre)
        private void FormTicketsAdmin_Load(object sender, EventArgs e)
        {
        }
    }
}