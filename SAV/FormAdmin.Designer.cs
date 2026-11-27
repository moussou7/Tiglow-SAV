namespace SAV
{
    partial class FormAdmin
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
            lblBienvenue = new Label();
            dgvRetours = new DataGridView();
            btnAccepter = new Button();
            bntRefuser = new Button();
            btnRecu = new Button();
            btnRembourser = new Button();
            btnRefuserRemboursement = new Button();
            btnStatistiques = new Button();
            btnTickets = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvRetours).BeginInit();
            SuspendLayout();
            // 
            // lblBienvenue
            // 
            lblBienvenue.AutoSize = true;
            lblBienvenue.Location = new Point(83, 37);
            lblBienvenue.Name = "lblBienvenue";
            lblBienvenue.Size = new Size(50, 20);
            lblBienvenue.TabIndex = 0;
            lblBienvenue.Text = "label1";
            lblBienvenue.Click += label1_Click;
            // 
            // dgvRetours
            // 
            dgvRetours.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvRetours.Location = new Point(83, 129);
            dgvRetours.Name = "dgvRetours";
            dgvRetours.RowHeadersWidth = 51;
            dgvRetours.Size = new Size(617, 210);
            dgvRetours.TabIndex = 1;
            // 
            // btnAccepter
            // 
            btnAccepter.Location = new Point(422, 37);
            btnAccepter.Name = "btnAccepter";
            btnAccepter.Size = new Size(196, 29);
            btnAccepter.TabIndex = 2;
            btnAccepter.Text = "Accepter le Retour";
            btnAccepter.UseVisualStyleBackColor = true;
            btnAccepter.Click += btnAccepter_Click;
            // 
            // bntRefuser
            // 
            bntRefuser.Location = new Point(218, 37);
            bntRefuser.Name = "bntRefuser";
            bntRefuser.Size = new Size(169, 29);
            bntRefuser.TabIndex = 3;
            bntRefuser.Text = "Refuser le Retour";
            bntRefuser.UseVisualStyleBackColor = true;
            bntRefuser.Click += bntRefuser_Click;
            // 
            // btnRecu
            // 
            btnRecu.Location = new Point(94, 81);
            btnRecu.Name = "btnRecu";
            btnRecu.Size = new Size(188, 29);
            btnRecu.TabIndex = 4;
            btnRecu.Text = "Marquer comme reçu";
            btnRecu.UseVisualStyleBackColor = true;
            btnRecu.Click += button1_Click;
            // 
            // btnRembourser
            // 
            btnRembourser.Location = new Point(110, 379);
            btnRembourser.Name = "btnRembourser";
            btnRembourser.Size = new Size(134, 29);
            btnRembourser.TabIndex = 5;
            btnRembourser.Text = "Rembourser";
            btnRembourser.UseVisualStyleBackColor = true;
            btnRembourser.Click += btnRembourser_Click;
            // 
            // btnRefuserRemboursement
            // 
            btnRefuserRemboursement.Location = new Point(345, 368);
            btnRefuserRemboursement.Name = "btnRefuserRemboursement";
            btnRefuserRemboursement.Size = new Size(205, 29);
            btnRefuserRemboursement.TabIndex = 6;
            btnRefuserRemboursement.Text = "Refuser le remboursement";
            btnRefuserRemboursement.UseVisualStyleBackColor = true;
            btnRefuserRemboursement.Click += btnRefuserRemboursement_Click;
            // 
            // btnStatistiques
            // 
            btnStatistiques.Location = new Point(372, 90);
            btnStatistiques.Name = "btnStatistiques";
            btnStatistiques.Size = new Size(94, 29);
            btnStatistiques.TabIndex = 7;
            btnStatistiques.Text = "Statistiques";
            btnStatistiques.UseVisualStyleBackColor = true;
            btnStatistiques.Click += btnStatistiques_Click;
            // 
            // btnTickets
            // 
            btnTickets.Location = new Point(269, 404);
            btnTickets.Name = "btnTickets";
            btnTickets.Size = new Size(94, 29);
            btnTickets.TabIndex = 8;
            btnTickets.Text = "Tickets";
            btnTickets.UseVisualStyleBackColor = true;
            btnTickets.Click += btnTickets_Click;
            // 
            // FormAdmin
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(882, 473);
            Controls.Add(btnTickets);
            Controls.Add(btnStatistiques);
            Controls.Add(btnRefuserRemboursement);
            Controls.Add(btnRembourser);
            Controls.Add(btnRecu);
            Controls.Add(bntRefuser);
            Controls.Add(btnAccepter);
            Controls.Add(dgvRetours);
            Controls.Add(lblBienvenue);
            Name = "FormAdmin";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "SAV - Administration";
            Load += FormAdmin_Load;
            ((System.ComponentModel.ISupportInitialize)dgvRetours).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblBienvenue;
        private DataGridView dgvRetours;
        private Button btnAccepter;
        private Button bntRefuser;
        private Button btnRecu;
        private Button btnRembourser;
        private Button btnRefuserRemboursement;
        private Button btnStatistiques;
        private Button btnTickets;
    }
}