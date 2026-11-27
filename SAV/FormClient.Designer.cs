namespace SAV
{
    partial class FormClient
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
            dgvCommandes = new DataGridView();
            label1 = new Label();
            txtMotif = new TextBox();
            btnDemanderRetour = new Button();
            label2 = new Label();
            dgvRetours = new DataGridView();
            btnMesTickets = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvCommandes).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvRetours).BeginInit();
            SuspendLayout();
            // 
            // lblBienvenue
            // 
            lblBienvenue.AutoSize = true;
            lblBienvenue.Location = new Point(470, 12);
            lblBienvenue.Name = "lblBienvenue";
            lblBienvenue.Size = new Size(50, 20);
            lblBienvenue.TabIndex = 0;
            lblBienvenue.Text = "label1";
            // 
            // dgvCommandes
            // 
            dgvCommandes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCommandes.Location = new Point(201, 108);
            dgvCommandes.Name = "dgvCommandes";
            dgvCommandes.RowHeadersWidth = 51;
            dgvCommandes.Size = new Size(669, 188);
            dgvCommandes.TabIndex = 1;
            dgvCommandes.CellContentClick += dgvCommandes_CellContentClick;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(673, 16);
            label1.Name = "label1";
            label1.Size = new Size(114, 20);
            label1.TabIndex = 2;
            label1.Text = "Motif du retour ";
            // 
            // txtMotif
            // 
            txtMotif.Location = new Point(805, 12);
            txtMotif.Name = "txtMotif";
            txtMotif.Size = new Size(125, 27);
            txtMotif.TabIndex = 3;
            // 
            // btnDemanderRetour
            // 
            btnDemanderRetour.Location = new Point(183, 16);
            btnDemanderRetour.Name = "btnDemanderRetour";
            btnDemanderRetour.Size = new Size(200, 29);
            btnDemanderRetour.TabIndex = 4;
            btnDemanderRetour.Text = "Demander Retour";
            btnDemanderRetour.UseVisualStyleBackColor = true;
            btnDemanderRetour.Click += btnDemanderRetour_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(122, 341);
            label2.Name = "label2";
            label2.Size = new Size(86, 20);
            label2.TabIndex = 5;
            label2.Text = "Mes retours";
            label2.Click += label2_Click;
            // 
            // dgvRetours
            // 
            dgvRetours.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvRetours.Location = new Point(231, 371);
            dgvRetours.Name = "dgvRetours";
            dgvRetours.RowHeadersWidth = 51;
            dgvRetours.Size = new Size(504, 172);
            dgvRetours.TabIndex = 6;
            // 
            // btnMesTickets
            // 
            btnMesTickets.Location = new Point(12, 51);
            btnMesTickets.Name = "btnMesTickets";
            btnMesTickets.Size = new Size(200, 29);
            btnMesTickets.TabIndex = 7;
            btnMesTickets.Text = "Mes Tickets ";
            btnMesTickets.UseVisualStyleBackColor = true;
            btnMesTickets.Click += btnMesTickets_Click;
            // 
            // FormClient
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1100, 735);
            Controls.Add(btnMesTickets);
            Controls.Add(dgvRetours);
            Controls.Add(label2);
            Controls.Add(btnDemanderRetour);
            Controls.Add(txtMotif);
            Controls.Add(label1);
            Controls.Add(dgvCommandes);
            Controls.Add(lblBienvenue);
            Name = "FormClient";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "SAV - Espace client";
            Load += FormClient_Load;
            ((System.ComponentModel.ISupportInitialize)dgvCommandes).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvRetours).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblBienvenue;
        private DataGridView dgvCommandes;
        private Label label1;
        private TextBox txtMotif;
        private Button btnDemanderRetour;
        private Label label2;
        private DataGridView dgvRetours;
        private Button btnMesTickets;
    }
}