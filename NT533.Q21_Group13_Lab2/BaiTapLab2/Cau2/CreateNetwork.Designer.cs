namespace NT533.Q21_Group13_Lab2.BaiTapLab2.Cau2
{
    partial class CreateNetwork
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
            txtSubnetName = new TextBox();
            txtNetworkAddress = new TextBox();
            label2 = new Label();
            label3 = new Label();
            txtGatewayIp = new TextBox();
            label4 = new Label();
            cbIpVersion = new ComboBox();
            btnCreate = new Button();
            btnCancel = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F);
            label1.Location = new Point(59, 35);
            label1.Name = "label1";
            label1.Size = new Size(140, 28);
            label1.TabIndex = 0;
            label1.Text = "Subnet Name: ";
            // 
            // txtSubnetName
            // 
            txtSubnetName.Font = new Font("Segoe UI", 10F);
            txtSubnetName.Location = new Point(59, 72);
            txtSubnetName.Name = "txtSubnetName";
            txtSubnetName.Size = new Size(307, 30);
            txtSubnetName.TabIndex = 1;
            // 
            // txtNetworkAddress
            // 
            txtNetworkAddress.Font = new Font("Segoe UI", 10F);
            txtNetworkAddress.Location = new Point(59, 155);
            txtNetworkAddress.Name = "txtNetworkAddress";
            txtNetworkAddress.Size = new Size(307, 30);
            txtNetworkAddress.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F);
            label2.Location = new Point(59, 118);
            label2.Name = "label2";
            label2.Size = new Size(166, 28);
            label2.TabIndex = 2;
            label2.Text = "Network Address:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F);
            label3.Location = new Point(59, 208);
            label3.Name = "label3";
            label3.Size = new Size(101, 28);
            label3.TabIndex = 4;
            label3.Text = "IP Version:";
            // 
            // txtGatewayIp
            // 
            txtGatewayIp.Font = new Font("Segoe UI", 10F);
            txtGatewayIp.Location = new Point(59, 330);
            txtGatewayIp.Name = "txtGatewayIp";
            txtGatewayIp.Size = new Size(307, 30);
            txtGatewayIp.TabIndex = 7;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F);
            label4.Location = new Point(59, 293);
            label4.Name = "label4";
            label4.Size = new Size(117, 28);
            label4.TabIndex = 6;
            label4.Text = "Gateway IP: ";
            // 
            // cbIpVersion
            // 
            cbIpVersion.FormattingEnabled = true;
            cbIpVersion.Items.AddRange(new object[] { "IPv4", "IPv6" });
            cbIpVersion.Location = new Point(59, 250);
            cbIpVersion.Name = "cbIpVersion";
            cbIpVersion.Size = new Size(307, 28);
            cbIpVersion.TabIndex = 8;
            // 
            // btnCreate
            // 
            btnCreate.Location = new Point(59, 392);
            btnCreate.Name = "btnCreate";
            btnCreate.Size = new Size(126, 29);
            btnCreate.TabIndex = 9;
            btnCreate.Text = "Create";
            btnCreate.UseVisualStyleBackColor = true;
            btnCreate.Click += btnCreate_Click_1;
            // 
            // btnCancel
            // 
            btnCancel.Location = new Point(240, 392);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(126, 29);
            btnCancel.TabIndex = 10;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click_1;
            // 
            // CreateNetwork
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(426, 459);
            Controls.Add(btnCancel);
            Controls.Add(btnCreate);
            Controls.Add(cbIpVersion);
            Controls.Add(txtGatewayIp);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(txtNetworkAddress);
            Controls.Add(label2);
            Controls.Add(txtSubnetName);
            Controls.Add(label1);
            Name = "CreateNetwork";
            Text = "CreateNetwork";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtSubnetName;
        private TextBox txtNetworkAddress;
        private Label label2;
        private Label label3;
        private TextBox txtGatewayIp;
        private Label label4;
        private ComboBox cbIpVersion;
        private Button btnCreate;
        private Button btnCancel;
    }
}