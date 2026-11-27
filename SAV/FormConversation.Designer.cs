namespace SAV
{
    partial class FormConversation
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
            lblSujet = new Label();
            txtConversation = new TextBox();
            txtNouveauMessage = new TextBox();
            btnEnvoyer = new Button();
            SuspendLayout();
            // 
            // lblSujet
            // 
            lblSujet.AutoSize = true;
            lblSujet.Location = new Point(20, 15);
            lblSujet.Name = "lblSujet";
            lblSujet.Size = new Size(48, 20);
            lblSujet.TabIndex = 0;
            lblSujet.Text = "Ticket";
            // 
            // txtConversation
            // 
            txtConversation.Location = new Point(20, 50);
            txtConversation.Multiline = true;
            txtConversation.Name = "txtConversation";
            txtConversation.ReadOnly = true;
            txtConversation.ScrollBars = ScrollBars.Vertical;
            txtConversation.Size = new Size(740, 340);
            txtConversation.TabIndex = 1;
            // 
            // txtNouveauMessage
            // 
            txtNouveauMessage.Location = new Point(20, 410);
            txtNouveauMessage.Multiline = true;
            txtNouveauMessage.Name = "txtNouveauMessage";
            txtNouveauMessage.Size = new Size(600, 80);
            txtNouveauMessage.TabIndex = 2;
            // 
            // btnEnvoyer
            // 
            btnEnvoyer.Location = new Point(640, 410);
            btnEnvoyer.Name = "btnEnvoyer";
            btnEnvoyer.Size = new Size(120, 40);
            btnEnvoyer.TabIndex = 3;
            btnEnvoyer.Text = "Envoyer";
            btnEnvoyer.UseVisualStyleBackColor = true;
            btnEnvoyer.Click += btnEnvoyer_Click;
            // 
            // FormConversation
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(782, 553);
            Controls.Add(btnEnvoyer);
            Controls.Add(txtNouveauMessage);
            Controls.Add(txtConversation);
            Controls.Add(lblSujet);
            Name = "FormConversation";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "SAV-Conversation";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblSujet;
        private TextBox txtConversation;
        private TextBox txtNouveauMessage;
        private Button btnEnvoyer;
    }
}