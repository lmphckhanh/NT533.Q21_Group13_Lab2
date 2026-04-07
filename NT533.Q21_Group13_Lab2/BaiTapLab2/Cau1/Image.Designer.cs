namespace NT533.Q21_Group13_Lab2.BaiTapLab2
{
    partial class Image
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
            dgvImages = new DataGridView();
            label1 = new Label();
            panel1 = new Panel();
            ((System.ComponentModel.ISupportInitialize)dgvImages).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // dgvImages
            // 
            dgvImages.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvImages.Location = new Point(1, 91);
            dgvImages.Name = "dgvImages";
            dgvImages.RowHeadersWidth = 51;
            dgvImages.Size = new Size(799, 360);
            dgvImages.TabIndex = 0;
            dgvImages.CellContentClick += dgvImages_CellContentClick;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 25F, FontStyle.Bold);
            label1.Location = new Point(308, 19);
            label1.Name = "label1";
            label1.Size = new Size(148, 57);
            label1.TabIndex = 1;
            label1.Text = "Image";
            label1.Click += label1_Click;
            // 
            // panel1
            // 
            panel1.Controls.Add(label1);
            panel1.Location = new Point(1, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(799, 85);
            panel1.TabIndex = 2;
            // 
            // Image
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(panel1);
            Controls.Add(dgvImages);
            Name = "Image";
            Text = "Image";
            Load += Image_Load;
            ((System.ComponentModel.ISupportInitialize)dgvImages).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvImages;
        private Label label1;
        private Panel panel1;
    }
}