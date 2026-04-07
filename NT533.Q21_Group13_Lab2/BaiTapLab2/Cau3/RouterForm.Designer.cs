namespace NT533.Q21_Group13_Lab2.BaiTapLab2.Cau3
{
    partial class RouterForm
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
            dgvRouters = new DataGridView();
            Select = new DataGridViewCheckBoxColumn();
            Name = new DataGridViewTextBoxColumn();
            Status = new DataGridViewTextBoxColumn();
            ExternalNetwork = new DataGridViewTextBoxColumn();
            AdminState = new DataGridViewTextBoxColumn();
            AvailabilityZones = new DataGridViewTextBoxColumn();
            ID = new DataGridViewTextBoxColumn();
            label1 = new Label();
            BtnCreate = new Button();
            btnDelete = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvRouters).BeginInit();
            SuspendLayout();
            // 
            // dgvRouters
            // 
            dgvRouters.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvRouters.Columns.AddRange(new DataGridViewColumn[] { Select, Name, Status, ExternalNetwork, AdminState, AvailabilityZones, ID });
            dgvRouters.Location = new Point(1, 151);
            dgvRouters.Name = "dgvRouters";
            dgvRouters.RowHeadersWidth = 51;
            dgvRouters.Size = new Size(798, 287);
            dgvRouters.TabIndex = 0;
            // 
            // Select
            // 
            Select.HeaderText = "Select";
            Select.MinimumWidth = 6;
            Select.Name = "Select";
            Select.Resizable = DataGridViewTriState.True;
            Select.SortMode = DataGridViewColumnSortMode.Automatic;
            Select.Width = 125;
            // 
            // Name
            // 
            Name.HeaderText = "Name";
            Name.MinimumWidth = 6;
            Name.Name = "Name";
            Name.Width = 125;
            // 
            // Status
            // 
            Status.HeaderText = "Status";
            Status.MinimumWidth = 6;
            Status.Name = "Status";
            Status.Width = 125;
            // 
            // ExternalNetwork
            // 
            ExternalNetwork.HeaderText = "External Network";
            ExternalNetwork.MinimumWidth = 6;
            ExternalNetwork.Name = "ExternalNetwork";
            ExternalNetwork.Width = 125;
            // 
            // AdminState
            // 
            AdminState.HeaderText = "Admin State";
            AdminState.MinimumWidth = 6;
            AdminState.Name = "AdminState";
            AdminState.Width = 125;
            // 
            // AvailabilityZones
            // 
            AvailabilityZones.HeaderText = "Availability Zones";
            AvailabilityZones.MinimumWidth = 6;
            AvailabilityZones.Name = "AvailabilityZones";
            AvailabilityZones.Width = 125;
            // 
            // ID
            // 
            ID.HeaderText = "ID";
            ID.MinimumWidth = 6;
            ID.Name = "ID";
            ID.Width = 125;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            label1.Location = new Point(307, 9);
            label1.Name = "label1";
            label1.Size = new Size(128, 46);
            label1.TabIndex = 1;
            label1.Text = "Router";
            // 
            // BtnCreate
            // 
            BtnCreate.Location = new Point(218, 80);
            BtnCreate.Name = "BtnCreate";
            BtnCreate.Size = new Size(134, 38);
            BtnCreate.TabIndex = 2;
            BtnCreate.Text = "Create Router";
            BtnCreate.UseVisualStyleBackColor = true;
            BtnCreate.Click += BtnCreate_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(414, 80);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(134, 38);
            btnDelete.TabIndex = 3;
            btnDelete.Text = "Delete Router";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // RouterForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnDelete);
            Controls.Add(BtnCreate);
            Controls.Add(label1);
            Controls.Add(dgvRouters);
            dgvRouters.Rows[0].Cells["Name"].Value = "My Router"; Text = "RouterForm";
            ((System.ComponentModel.ISupportInitialize)dgvRouters).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvRouters;
        private Label label1;
        private Button BtnCreate;
        private Button btnDelete;
        private DataGridViewCheckBoxColumn Select;
        private DataGridViewTextBoxColumn Name;
        private DataGridViewTextBoxColumn Status;
        private DataGridViewTextBoxColumn ExternalNetwork;
        private DataGridViewTextBoxColumn AdminState;
        private DataGridViewTextBoxColumn AvailabilityZones;
        private DataGridViewTextBoxColumn ID;
    }
}