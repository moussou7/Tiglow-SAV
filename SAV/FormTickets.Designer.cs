namespace SAV
{
    partial class FormTickets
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
            txtSujet = new TextBox();
            btnCreerTicket = new Button();
            dgvTickets = new DataGridView();
            btnOuvrirTicket = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvTickets).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(100, 67);
            label1.Name = "label1";
            label1.Size = new Size(103, 20);
            label1.TabIndex = 0;
            label1.Text = "Sujet du ticket";
            label1.Click += label1_Click;
            // 
            // txtSujet
            // 
            txtSujet.Location = new Point(228, 84);
            txtSujet.Name = "txtSujet";
            txtSujet.Size = new Size(125, 27);
            txtSujet.TabIndex = 1;
            // 
            // btnCreerTicket
            // 
            btnCreerTicket.Location = new Point(372, 42);
            btnCreerTicket.Name = "btnCreerTicket";
            btnCreerTicket.Size = new Size(152, 29);
            btnCreerTicket.TabIndex = 2;
            btnCreerTicket.Text = "Créer le ticket";
            btnCreerTicket.UseVisualStyleBackColor = true;
            btnCreerTicket.Click += btnCreerTicket_Click_1;
            // 
            // dgvTickets
            // 
            dgvTickets.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTickets.Location = new Point(149, 155);
            dgvTickets.Name = "dgvTickets";
            dgvTickets.RowHeadersWidth = 51;
            dgvTickets.Size = new Size(502, 201);
            dgvTickets.TabIndex = 3;
            // 
            // btnOuvrirTicket
            // 
            btnOuvrirTicket.Location = new Point(372, 84);
            btnOuvrirTicket.Name = "btnOuvrirTicket";
            btnOuvrirTicket.Size = new Size(137, 29);
            btnOuvrirTicket.TabIndex = 4;
            btnOuvrirTicket.Text = "Ouvrir le ticket";
            btnOuvrirTicket.UseVisualStyleBackColor = true;
            btnOuvrirTicket.Click += btnOuvrirTicket_Click;
            // 
            // FormTickets
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnOuvrirTicket);
            Controls.Add(dgvTickets);
            Controls.Add(btnCreerTicket);
            Controls.Add(txtSujet);
            Controls.Add(label1);
            Name = "FormTickets";
            Text = "FormTickets";
            ((System.ComponentModel.ISupportInitialize)dgvTickets).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtSujet;
        private Button btnCreerTicket;
        private DataGridView dgvTickets;
        private Button btnOuvrirTicket;
    }
}