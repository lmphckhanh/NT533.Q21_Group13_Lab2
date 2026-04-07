namespace NT533.Q21_Group13_Lab2.BaiTapLab2.Cau2
{
    partial class Addnetwork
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
            lblName = new Label();
            tbNetworkName = new TextBox();
            btnCreateNetwork = new Button();
            cbAdminState = new CheckBox();
            cbCreateSubnet = new CheckBox();
            SuspendLayout();
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Font = new Font("Segoe UI", 12F);
            lblName.Location = new Point(48, 28);
            lblName.Name = "lblName";
            lblName.Size = new Size(153, 28);
            lblName.TabIndex = 0;
            lblName.Text = "Network Name: ";
            // 
            // tbNetworkName
            // 
            tbNetworkName.Font = new Font("Segoe UI", 12F);
            tbNetworkName.Location = new Point(48, 76);
            tbNetworkName.Name = "tbNetworkName";
            tbNetworkName.Size = new Size(385, 34);
            tbNetworkName.TabIndex = 1;
            // 
            // btnCreateNetwork
            // 
            btnCreateNetwork.Location = new Point(48, 215);
            btnCreateNetwork.Name = "btnCreateNetwork";
            btnCreateNetwork.Size = new Size(153, 29);
            btnCreateNetwork.TabIndex = 2;
            btnCreateNetwork.Text = "Create Network";
            btnCreateNetwork.UseVisualStyleBackColor = true;
            btnCreateNetwork.Click += btnCreateNetwork_Click_1;
            // 
            // cbAdminState
            // 
            cbAdminState.AutoSize = true;
            cbAdminState.Location = new Point(48, 130);
            cbAdminState.Name = "cbAdminState";
            cbAdminState.Size = new Size(162, 24);
            cbAdminState.TabIndex = 3;
            cbAdminState.Text = "Enable Admin State";
            cbAdminState.UseVisualStyleBackColor = true;
            // 
            // cbCreateSubnet
            // 
            cbCreateSubnet.AutoSize = true;
            cbCreateSubnet.Location = new Point(48, 169);
            cbCreateSubnet.Name = "cbCreateSubnet";
            cbCreateSubnet.Size = new Size(124, 24);
            cbCreateSubnet.TabIndex = 4;
            cbCreateSubnet.Text = "Create Subnet";
            cbCreateSubnet.UseVisualStyleBackColor = true;
            // 
            // Addnetwork
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(572, 280);
            Controls.Add(cbCreateSubnet);
            Controls.Add(cbAdminState);
            Controls.Add(btnCreateNetwork);
            Controls.Add(tbNetworkName);
            Controls.Add(lblName);
            Name = "Addnetwork";
            Text = "Addnetwork";
            Load += btnCreateNetwork_Click_1;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblName;
        private TextBox tbNetworkName;
        private Button btnCreateNetwork;
        private CheckBox cbAdminState;
        private CheckBox cbCreateSubnet;
    }
}