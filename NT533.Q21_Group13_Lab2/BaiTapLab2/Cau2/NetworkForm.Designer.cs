namespace NT533.Q21_Group13_Lab2.BaiTapLab2.Cau2
{
    partial class NetworkForm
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
            dgvNetworks = new DataGridView();
            label1 = new Label();
            Btn_Add = new Button();
            Btn_Delete = new Button();
            colSelect = new DataGridViewCheckBoxColumn();
            colName = new DataGridViewTextBoxColumn();
            colSubnets = new DataGridViewTextBoxColumn();
            colShared = new DataGridViewTextBoxColumn();
            colExternal = new DataGridViewTextBoxColumn();
            colStatus = new DataGridViewTextBoxColumn();
            colAdminState = new DataGridViewTextBoxColumn();
            colId = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)dgvNetworks).BeginInit();
            SuspendLayout();
            // 
            // dgvNetworks
            // 
            dgvNetworks.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvNetworks.Columns.AddRange(new DataGridViewColumn[] { colSelect, colName, colSubnets, colShared, colExternal, colStatus, colAdminState, colId });
            dgvNetworks.Location = new Point(0, 174);
            dgvNetworks.Name = "dgvNetworks";
            dgvNetworks.RowHeadersWidth = 51;
            dgvNetworks.Size = new Size(800, 264);
            dgvNetworks.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            label1.Location = new Point(304, 9);
            label1.Name = "label1";
            label1.Size = new Size(159, 46);
            label1.TabIndex = 1;
            label1.Text = "Network";
            // 
            // Btn_Add
            // 
            Btn_Add.Font = new Font("Segoe UI", 9F);
            Btn_Add.Location = new Point(173, 79);
            Btn_Add.Name = "Btn_Add";
            Btn_Add.Size = new Size(131, 45);
            Btn_Add.TabIndex = 2;
            Btn_Add.Text = "Add Network";
            Btn_Add.UseVisualStyleBackColor = true;
            Btn_Add.Click += Btn_Add_Click;
            // 
            // Btn_Delete
            // 
            Btn_Delete.Font = new Font("Segoe UI", 9F);
            Btn_Delete.Location = new Point(435, 79);
            Btn_Delete.Name = "Btn_Delete";
            Btn_Delete.Size = new Size(131, 45);
            Btn_Delete.TabIndex = 3;
            Btn_Delete.Text = "Delete Network";
            Btn_Delete.UseVisualStyleBackColor = true;
            Btn_Delete.Click += button2_Click;
            // 
            // colSelect
            // 
            colSelect.HeaderText = "Select";
            colSelect.MinimumWidth = 6;
            colSelect.Name = "colSelect";
            colSelect.Resizable = DataGridViewTriState.True;
            colSelect.SortMode = DataGridViewColumnSortMode.Automatic;
            colSelect.Width = 125;
            // 
            // colName
            // 
            colName.HeaderText = "Name";
            colName.MinimumWidth = 6;
            colName.Name = "colName";
            colName.Width = 125;
            // 
            // colSubnets
            // 
            colSubnets.HeaderText = "Subnets Associated";
            colSubnets.MinimumWidth = 6;
            colSubnets.Name = "colSubnets";
            colSubnets.Width = 125;
            // 
            // colShared
            // 
            colShared.HeaderText = "Shared";
            colShared.MinimumWidth = 6;
            colShared.Name = "colShared";
            colShared.Width = 125;
            // 
            // colExternal
            // 
            colExternal.HeaderText = "External";
            colExternal.MinimumWidth = 6;
            colExternal.Name = "colExternal";
            colExternal.Width = 125;
            // 
            // colStatus
            // 
            colStatus.HeaderText = "Status";
            colStatus.MinimumWidth = 6;
            colStatus.Name = "colStatus";
            colStatus.Width = 125;
            // 
            // colAdminState
            // 
            colAdminState.HeaderText = "Admin State";
            colAdminState.MinimumWidth = 6;
            colAdminState.Name = "colAdminState";
            colAdminState.Width = 125;
            // 
            // colId
            // 
            colId.HeaderText = "Column1ID";
            colId.MinimumWidth = 6;
            colId.Name = "colId";
            colId.Width = 125;
            // 
            // NetworkForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(Btn_Delete);
            Controls.Add(Btn_Add);
            Controls.Add(label1);
            Controls.Add(dgvNetworks);
            Name = "NetworkForm";
            Text = "Network";
            Load += NetworkForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvNetworks).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvNetworks;
        private Label label1;
        private Button Btn_Add;
        private Button Btn_Delete;
        private DataGridViewCheckBoxColumn colSelect;
        private DataGridViewTextBoxColumn colName;
        private DataGridViewTextBoxColumn colSubnets;
        private DataGridViewTextBoxColumn colShared;
        private DataGridViewTextBoxColumn colExternal;
        private DataGridViewTextBoxColumn colStatus;
        private DataGridViewTextBoxColumn colAdminState;
        private DataGridViewTextBoxColumn colId;
    }
}