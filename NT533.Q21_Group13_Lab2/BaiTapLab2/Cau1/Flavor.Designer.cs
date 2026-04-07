namespace NT533.Q21_Group13_Lab2.BaiTapLab2.Cau1
{
    partial class Flavor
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
            dgvFlavors = new DataGridView();
            name = new DataGridViewTextBoxColumn();
            vcpus = new DataGridViewTextBoxColumn();
            ram = new DataGridViewTextBoxColumn();
            disk = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)dgvFlavors).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            label1.Location = new Point(329, 24);
            label1.Name = "label1";
            label1.Size = new Size(119, 46);
            label1.TabIndex = 0;
            label1.Text = "Flavor";
            // 
            // dgvFlavors
            // 
            dgvFlavors.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvFlavors.Columns.AddRange(new DataGridViewColumn[] { name, vcpus, ram, disk });
            dgvFlavors.Location = new Point(-1, 115);
            dgvFlavors.Name = "dgvFlavors";
            dgvFlavors.RowHeadersWidth = 51;
            dgvFlavors.Size = new Size(800, 263);
            dgvFlavors.TabIndex = 1;
            // 
            // name
            // 
            name.HeaderText = "Name";
            name.MinimumWidth = 6;
            name.Name = "name";
            name.Width = 125;
            // 
            // vcpus
            // 
            vcpus.HeaderText = "VCPUs";
            vcpus.MinimumWidth = 6;
            vcpus.Name = "vcpus";
            vcpus.Width = 125;
            // 
            // ram
            // 
            ram.HeaderText = "RAM (MB)";
            ram.MinimumWidth = 6;
            ram.Name = "ram";
            ram.Width = 125;
            // 
            // disk
            // 
            disk.HeaderText = "Root Disk (GB)";
            disk.MinimumWidth = 6;
            disk.Name = "disk";
            disk.Width = 125;
            // 
            // Flavor
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(dgvFlavors);
            Controls.Add(label1);
            Name = "Flavor";
            Text = "Flavor";
            ((System.ComponentModel.ISupportInitialize)dgvFlavors).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private DataGridView dgvFlavors;
        private DataGridViewTextBoxColumn name;
        private DataGridViewTextBoxColumn vcpus;
        private DataGridViewTextBoxColumn ram;
        private DataGridViewTextBoxColumn disk;
    }
}