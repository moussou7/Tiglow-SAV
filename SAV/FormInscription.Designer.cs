namespace SAV
{
    partial class FormInscription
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
            labbel1 = new Label();
            labbel2 = new Label();
            labbel3 = new Label();
            label4 = new Label();
            labbel4 = new Label();
            labbel5 = new Label();
            txtInscrire = new Button();
            txtName = new TextBox();
            txtTelephone = new TextBox();
            txtEmail = new TextBox();
            txtPrenom = new TextBox();
            txtMotdePasse = new TextBox();
            SuspendLayout();
            // 
            // labbel1
            // 
            labbel1.AutoSize = true;
            labbel1.Location = new Point(190, 81);
            labbel1.Name = "labbel1";
            labbel1.Size = new Size(42, 20);
            labbel1.TabIndex = 0;
            labbel1.Text = "Nom";
            // 
            // labbel2
            // 
            labbel2.AutoSize = true;
            labbel2.Location = new Point(113, 130);
            labbel2.Name = "labbel2";
            labbel2.Size = new Size(60, 20);
            labbel2.TabIndex = 1;
            labbel2.Text = "Prenom";
            labbel2.Click += txtPrenom_Click;
            // 
            // labbel3
            // 
            labbel3.AutoSize = true;
            labbel3.Location = new Point(113, 203);
            labbel3.Name = "labbel3";
            labbel3.Size = new Size(46, 20);
            labbel3.TabIndex = 2;
            labbel3.Text = "Email";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(113, 364);
            label4.Name = "label4";
            label4.Size = new Size(0, 20);
            label4.TabIndex = 3;
            // 
            // labbel4
            // 
            labbel4.AutoSize = true;
            labbel4.Location = new Point(113, 288);
            labbel4.Name = "labbel4";
            labbel4.Size = new Size(78, 20);
            labbel4.TabIndex = 4;
            labbel4.Text = "Telephone";
            // 
            // labbel5
            // 
            labbel5.AutoSize = true;
            labbel5.Location = new Point(361, 215);
            labbel5.Name = "labbel5";
            labbel5.Size = new Size(97, 25);
            labbel5.TabIndex = 5;
            labbel5.Text = "Mot de Passe";
            labbel5.UseCompatibleTextRendering = true;
            // 
            // txtInscrire
            // 
            txtInscrire.Location = new Point(450, 72);
            txtInscrire.Name = "txtInscrire";
            txtInscrire.Size = new Size(94, 29);
            txtInscrire.TabIndex = 6;
            txtInscrire.Text = "S'Inscrire";
            txtInscrire.UseVisualStyleBackColor = true;
            txtInscrire.Click += txtInscrire_Click;
            // 
            // txtName
            // 
            txtName.Location = new Point(238, 78);
            txtName.Name = "txtName";
            txtName.Size = new Size(125, 27);
            txtName.TabIndex = 7;
            txtName.TextChanged += txtName_TextChanged;
            // 
            // txtTelephone
            // 
            txtTelephone.Location = new Point(225, 285);
            txtTelephone.Name = "txtTelephone";
            txtTelephone.Size = new Size(125, 27);
            txtTelephone.TabIndex = 10;
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(203, 196);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(125, 27);
            txtEmail.TabIndex = 11;
            // 
            // txtPrenom
            // 
            txtPrenom.Location = new Point(203, 130);
            txtPrenom.Name = "txtPrenom";
            txtPrenom.Size = new Size(125, 27);
            txtPrenom.TabIndex = 12;
            // 
            // txtMotdePasse
            // 
            txtMotdePasse.Location = new Point(487, 203);
            txtMotdePasse.Name = "txtMotdePasse";
            txtMotdePasse.Size = new Size(125, 27);
            txtMotdePasse.TabIndex = 13;
            // 
            // FormInscription
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(txtMotdePasse);
            Controls.Add(txtPrenom);
            Controls.Add(txtEmail);
            Controls.Add(txtTelephone);
            Controls.Add(txtName);
            Controls.Add(txtInscrire);
            Controls.Add(labbel5);
            Controls.Add(labbel4);
            Controls.Add(label4);
            Controls.Add(labbel3);
            Controls.Add(labbel2);
            Controls.Add(labbel1);
            Name = "FormInscription";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "SAV - Inscription";
            Load += FormInscription_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labbel1;
        private Label labbel2;
        private Label labbel3;
        private Label label4;
        private Label labbel4;
        private Label labbel5;
        private Button txtInscrire;
        private TextBox txtName;
        private TextBox txtTelephone;
        private TextBox txtEmail;
        private TextBox txtPrenom;
        private TextBox txtMotdePasse;
    }
}