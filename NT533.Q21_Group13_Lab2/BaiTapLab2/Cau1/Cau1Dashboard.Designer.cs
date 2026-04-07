namespace NT533.Q21_Group13_Lab2.BaiTapLab2.Cau1
{
    partial class Cau1Dashboard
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
            btnFlavor = new Button();
            btnImage = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            label1.Location = new Point(186, 22);
            label1.Name = "label1";
            label1.Size = new Size(109, 46);
            label1.TabIndex = 0;
            label1.Text = "Câu 1";
            // 
            // btnFlavor
            // 
            btnFlavor.Font = new Font("Segoe UI", 12F);
            btnFlavor.Location = new Point(52, 108);
            btnFlavor.Name = "btnFlavor";
            btnFlavor.Size = new Size(116, 56);
            btnFlavor.TabIndex = 1;
            btnFlavor.Text = "Flavor";
            btnFlavor.UseVisualStyleBackColor = true;
            // 
            // btnImage
            // 
            btnImage.Font = new Font("Segoe UI", 12F);
            btnImage.Location = new Point(292, 108);
            btnImage.Name = "btnImage";
            btnImage.Size = new Size(116, 56);
            btnImage.TabIndex = 2;
            btnImage.Text = "Image";
            btnImage.UseVisualStyleBackColor = true;
            btnImage.Click += btnImage_Click;
            // 
            // Cau1Dashboard
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(527, 229);
            Controls.Add(btnImage);
            Controls.Add(btnFlavor);
            Controls.Add(label1);
            Name = "Cau1Dashboard";
            Text = "Cai1Dashboard";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button btnFlavor;
        private Button btnImage;
    }
}