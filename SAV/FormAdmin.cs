using System;
using System.Windows.Forms;
using SAV.Controllers;
using SAV.Models;

namespace SAV
{
    public partial class FormAdmin : Form
    {
        private readonly Client _admin;
        private readonly RetourController _controller = new RetourController();

        public FormAdmin(Client client)
        {
            InitializeComponent();
            _admin = client;
            lblBienvenue.Text = $"Espace administrateur - {client.Prenom} {client.Nom}";
            ChargerRetours();
        }

        private void ChargerRetours()
        {
            dgvRetours.DataSource = _controller.ObtenirTous();

            dgvRetours.ReadOnly = true;
            dgvRetours.AllowUserToAddRows = false;
            dgvRetours.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            dgvRetours.Columns["Id"]!.HeaderText = "N° retour";
            dgvRetours.Columns["DateCreation"]!.HeaderText = "Date";
            dgvRetours.Columns["NomClient"]!.HeaderText = "Client";
            dgvRetours.Columns["IdCommande"]!.HeaderText = "N° commande";
            dgvRetours.Columns["Motif"]!.HeaderText = "Motif";
            dgvRetours.Columns["Statut"]!.HeaderText = "Statut";
        }

        private void TraiterSelection(bool accepter)
        {
            var retour = dgvRetours.CurrentRow?.DataBoundItem as RetourAdmin;

            if (retour == null)
            {
                MessageBox.Show("Sélectionnez d'abord un retour dans le tableau.", "Information",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string erreur = _controller.Traiter(retour.Id, _admin.Id, accepter);

            if (erreur != "")
            {
                MessageBox.Show(erreur, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            ChargerRetours();
        }

        private void label1_Click(object sender, EventArgs e)
        {
        }

        private void btnAccepter_Click(object sender, EventArgs e)
        {
            TraiterSelection(true);
        }

        private void bntRefuser_Click(object sender, EventArgs e)
        {
            TraiterSelection(false);
        }

        private void FormAdmin_Load(object sender, EventArgs e)
        {
        }

        private void button1_Click(object sender, EventArgs e)
        {
            ExecuterAction(_controller.MarquerRecu);
        }
        private void ExecuterAction(Func<int, string> action)
        {
            var retour = dgvRetours.CurrentRow?.DataBoundItem as RetourAdmin;

            if (retour == null)
            {
                MessageBox.Show("Sélectionnez d'abord un retour dans le tableau.", "Information",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string erreur = action(retour.Id);

            if (erreur != "")
            {
                MessageBox.Show(erreur, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            ChargerRetours();
        }


        private void btnRembourser_Click(object sender, EventArgs e)
        {

        }

        private void btnRefuserRemboursement_Click(object sender, EventArgs e)
        {

        }

        private void btnStatistiques_Click(object sender, EventArgs e)
        {
            // Ouvre la fenêtre des statistiques. ShowDialog : on attend sa fermeture.
            var fenetre = new FormStatistiques();
            fenetre.ShowDialog();
        }

        private void btnTickets_Click(object sender, EventArgs e)
        {
            // Ouvre la liste des tickets en lui passant l'admin connecté
            var fenetre = new FormTicketsAdmin(_admin);
            fenetre.ShowDialog();
        }
    }
}