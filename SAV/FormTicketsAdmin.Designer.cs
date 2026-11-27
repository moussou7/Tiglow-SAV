namespace SAV
{
    partial class FormTicketsAdmin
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
            dgvTickets = new DataGridView();
            btnOuvrir = new Button();
            btnCloturer = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvTickets).BeginInit();
            SuspendLayout();
            // 
            // dgvTickets
            // 
            dgvTickets.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTickets.Location = new Point(34, 37);
            dgvTickets.Name = "dgvTickets";
            dgvTickets.RowHeadersWidth = 51;
            dgvTickets.Size = new Size(300, 188);
            dgvTickets.TabIndex = 0;
            // 
            // btnOuvrir
            // 
            btnOuvrir.Location = new Point(437, 44);
            btnOuvrir.Name = "btnOuvrir";
            btnOuvrir.Size = new Size(131, 29);
            btnOuvrir.TabIndex = 1;
            btnOuvrir.Text = "Ouvrir le ticket";
            btnOuvrir.UseVisualStyleBackColor = true;
            btnOuvrir.Click += btnOuvrir_Click;
            // 
            // btnCloturer
            // 
            btnCloturer.Location = new Point(437, 104);
            btnCloturer.Name = "btnCloturer";
            btnCloturer.Size = new Size(156, 29);
            btnCloturer.TabIndex = 2;
            btnCloturer.Text = "Clôturer le ticket";
            btnCloturer.UseVisualStyleBackColor = true;
            btnCloturer.Click += btnCloturer_Click;
            // 
            // FormTicketsAdmin
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnCloturer);
            Controls.Add(btnOuvrir);
            Controls.Add(dgvTickets);
            Name = "FormTicketsAdmin";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "SAV - Tickets (admin)";
            ((System.ComponentModel.ISupportInitialize)dgvTickets).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvTickets;
        private Button btnOuvrir;
        private Button btnCloturer;
    }
}