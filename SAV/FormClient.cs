using System;   
using SAV.Models;
using SAV.Controllers;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace SAV
{
    public partial class FormClient : Form
    {

        // AJOUT 1 : le client connecté, mémorisé pour pouvoir le passer à d'autres fenêtres
        private readonly Client _client;
        public FormClient(Client client)
        {
            InitializeComponent();
            _client = client;
            lblBienvenue.Text = $"Espace client - {client.Prenom} {client.Nom}";
            ChargerCommandes(client.Id);
            ChargerRetours(client.Id);
        }

        private void ChargerCommandes(int idClient)
        {
            var controller = new CommandeController();
            dgvCommandes.DataSource = controller.ObtenirParClient(idClient);

            dgvCommandes.ReadOnly = true;
            dgvCommandes.AllowUserToAddRows = false;
            dgvCommandes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            dgvCommandes.Columns["Id"]!.HeaderText = "N° commande";
            dgvCommandes.Columns["Date"]!.HeaderText = "Date";
            dgvCommandes.Columns["Statut"]!.HeaderText = "Statut";
            dgvCommandes.Columns["MontantTotal"]!.HeaderText = "Montant (€)";
            dgvCommandes.Columns["IdClient"]!.Visible = false;
        }



        private void FormClient_Load(object sender, EventArgs e)
        {

        }

        private void btnDemanderRetour_Click(object sender, EventArgs e)
        {
            var commande = dgvCommandes.CurrentRow?.DataBoundItem as Commande;

            if (commande == null)
            {
                MessageBox.Show("Sélectionnez d'abord une commande dans le tableau.", "Information",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var controller = new RetourController();
            string erreur = controller.Creer(commande.IdClient, commande.Id, txtMotif.Text);

            if (erreur != "")
            {
                MessageBox.Show(erreur, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            MessageBox.Show("Votre demande de retour a bien été enregistrée.", "Retour demandé");
            txtMotif.Text = "";

            ChargerRetours(commande.IdClient);
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void dgvCommandes_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
        private void ChargerRetours(int idClient)
        {
            var controller = new RetourController();
            dgvRetours.DataSource = controller.ObtenirParClient(idClient);

            dgvRetours.ReadOnly = true;
            dgvRetours.AllowUserToAddRows = false;
            dgvRetours.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            dgvRetours.Columns["Id"]!.HeaderText = "N° retour";
            dgvRetours.Columns["DateCreation"]!.HeaderText = "Date";
            dgvRetours.Columns["IdCommande"]!.HeaderText = "N° commande";
            dgvRetours.Columns["Motif"]!.HeaderText = "Motif";
            dgvRetours.Columns["Statut"]!.HeaderText = "Statut";
            dgvRetours.Columns["NomClient"]!.Visible = false;
        }

        private void btnMesTickets_Click(object sender, EventArgs e)
        {
            // Ouvre la fenêtre des tickets en lui passant le client connecté.
            // ShowDialog : l'espace client attend la fermeture de la fenêtre des tickets.
            var fenetre = new FormTickets(_client);
            fenetre.ShowDialog();
        }
    }
}
