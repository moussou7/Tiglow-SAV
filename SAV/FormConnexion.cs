using System;
using System.Collections.Generic;
using System.ComponentModel;
using SAV.Controllers;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace SAV
{

    public partial class FormConnexion : Form
    {
        public FormConnexion()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void bntConnexion_Click(object sender, EventArgs e)
        {
            var controller = new ClientController();
            var client = controller.Connexion(txtEmail.Text, txtMotdePasse.Text);

            if (client == null)
            {
                MessageBox.Show("Email ou mot de passe incorrect.", "Erreur",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Form suivant;
            if (client.EstAdmin)
                suivant = new FormAdmin(client);
            else
                suivant = new FormClient(client);

            this.Hide();
            suivant.FormClosed += (s, args) => this.Close();
            suivant.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void FormConnexion_Load(object sender, EventArgs e)
        {

        }

        private void bntCreerCompte_Click(object sender, EventArgs e)
        {
            var fenetre = new FormInscription();
            fenetre.ShowDialog();
        }
    }
}
