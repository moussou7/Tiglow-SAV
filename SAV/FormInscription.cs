using System;
using System.Collections.Generic;
using SAV.Controllers;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace SAV
{
    public partial class FormInscription : Form
    {
        public FormInscription()
        {
            InitializeComponent();
        }

        private void FormInscription_Load(object sender, EventArgs e)
        {

        }

        private void txtPrenom_Click(object sender, EventArgs e)
        {

        }

        private void txtName_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtInscrire_Click(object sender, EventArgs e)
        {
            var controller = new ClientController();
            string erreur = controller.Inscrire(
                txtName.Text.Trim(),
                txtPrenom.Text.Trim(),
                txtEmail.Text.Trim(),
                txtMotdePasse.Text,
                txtTelephone.Text.Trim());

            if (erreur != "")
            {
                MessageBox.Show(erreur, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            MessageBox.Show("Compte créé, vous pouvez maintenant vous connecter.", "Inscription réussie");
            this.Close();
        }
    }
}
