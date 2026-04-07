namespace NT533.Q21_Group13_Lab2
{
    partial class Token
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
            txtToken = new TextBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 25F, FontStyle.Bold);
            label1.Location = new Point(320, 24);
            label1.Name = "label1";
            label1.Size = new Size(142, 57);
            label1.TabIndex = 0;
            label1.Text = "Token";
            // 
            // txtToken
            // 
            txtToken.Location = new Point(12, 103);
            txtToken.Multiline = true;
            txtToken.Name = "txtToken";
            txtToken.Size = new Size(776, 280);
            txtToken.TabIndex = 1;
            txtToken.TextChanged += txtToken_TextChanged;
            // 
            // Token
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(txtToken);
            Controls.Add(label1);
            Name = "Token";
            Text = "Token";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtToken;
    }
}