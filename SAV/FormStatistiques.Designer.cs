namespace SAV
{
    partial class FormStatistiques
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
            txtStats = new TextBox();
            SuspendLayout();
            // 
            // txtStats
            // 
            txtStats.Location = new Point(20, 20);
            txtStats.Multiline = true;
            txtStats.Name = "txtStats";
            txtStats.ReadOnly = true;
            txtStats.ScrollBars = ScrollBars.Vertical;
            txtStats.Size = new Size(540, 360);
            txtStats.TabIndex = 0;
            // 
            // FormStatistiques
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(582, 413);
            Controls.Add(txtStats);
            Name = "FormStatistiques";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "SAV - Statistiques";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtStats;
    }
}