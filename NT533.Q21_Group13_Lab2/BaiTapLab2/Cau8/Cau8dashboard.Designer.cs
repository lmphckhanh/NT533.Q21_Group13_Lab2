namespace NT533.Q21_Group13_Lab2.BaiTapLab2.Cau8
{
    partial class Cau8dashboard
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
            DGV_LBs = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)DGV_LBs).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Arial Narrow", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(205, 38);
            label1.Name = "label1";
            label1.Size = new Size(537, 57);
            label1.TabIndex = 0;
            label1.Text = "LoadBalancer Management";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // DGV_LBs
            // 
            DGV_LBs.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            DGV_LBs.Location = new Point(23, 98);
            DGV_LBs.MultiSelect = false;
            DGV_LBs.Name = "DGV_LBs";
            DGV_LBs.RowHeadersWidth = 62;
            DGV_LBs.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            DGV_LBs.Size = new Size(873, 421);
            DGV_LBs.TabIndex = 1;
            DGV_LBs.CellContentDoubleClick += DGV_LBs_CellContentDoubleClick;
            // 
            // Cau8dashboard
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(908, 566);
            Controls.Add(DGV_LBs);
            Controls.Add(label1);
            Name = "Cau8dashboard";
            Text = "Cau8dashboard";
            ((System.ComponentModel.ISupportInitialize)DGV_LBs).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private DataGridView DGV_LBs;
    }
}