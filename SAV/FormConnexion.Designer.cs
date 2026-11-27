namespace SAV
{
    partial class FormConnexion
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            txtEmail = new TextBox();
            txtMotdePasse = new TextBox();
            bntConnexion = new Button();
            bntCréerCompte = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(158, 277);
            label1.Name = "label1";
            label1.Size = new Size(46, 20);
            label1.TabIndex = 0;
            label1.Text = "Email";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(401, 277);
            label2.Name = "label2";
            label2.Size = new Size(97, 25);
            label2.TabIndex = 1;
            label2.Text = "Mot de Passe";
            label2.UseCompatibleTextRendering = true;
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(132, 224);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(125, 27);
            txtEmail.TabIndex = 2;
            // 
            // txtMotdePasse
            // 
            txtMotdePasse.Location = new Point(338, 212);
            txtMotdePasse.Name = "txtMotdePasse";
            txtMotdePasse.Size = new Size(125, 27);
            txtMotdePasse.TabIndex = 3;
            // 
            // bntConnexion
            // 
            bntConnexion.Location = new Point(479, 79);
            bntConnexion.Name = "bntConnexion";
            bntConnexion.Size = new Size(145, 29);
            bntConnexion.TabIndex = 4;
            bntConnexion.Text = "Se connecter";
            bntConnexion.UseVisualStyleBackColor = true;
            bntConnexion.Click += bntConnexion_Click;
            // 
            // bntCréerCompte
            // 
            bntCréerCompte.Location = new Point(217, 123);
            bntCréerCompte.Name = "bntCréerCompte";
            bntCréerCompte.Size = new Size(160, 29);
            bntCréerCompte.TabIndex = 5;
            bntCréerCompte.Text = "Créer un compte";
            bntCréerCompte.UseVisualStyleBackColor = true;
            bntCréerCompte.Click += bntCreerCompte_Click;
            // 
            // FormConnexion
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(bntCréerCompte);
            Controls.Add(bntConnexion);
            Controls.Add(txtMotdePasse);
            Controls.Add(txtEmail);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "FormConnexion";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "SAV - Connexion ";
            Load += FormConnexion_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox txtEmail;
        private TextBox txtMotdePasse;
        private Button bntConnexion;
        private Button bntCréerCompte;
    }
}