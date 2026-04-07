namespace NT533.Q21_Group13_Lab2.BaiTapLab2.Cau3
{
    partial class CreateRouter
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
            txtRouterName = new TextBox();
            chkAdminState = new CheckBox();
            label2 = new Label();
            cbExternalNetwork = new ComboBox();
            btnCreateRouter = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F);
            label1.Location = new Point(29, 44);
            label1.Name = "label1";
            label1.Size = new Size(136, 28);
            label1.TabIndex = 0;
            label1.Text = "Router Name: ";
            // 
            // txtRouterName
            // 
            txtRouterName.Location = new Point(42, 88);
            txtRouterName.Name = "txtRouterName";
            txtRouterName.Size = new Size(312, 27);
            txtRouterName.TabIndex = 1;
            // 
            // chkAdminState
            // 
            chkAdminState.AutoSize = true;
            chkAdminState.Location = new Point(33, 136);
            chkAdminState.Name = "chkAdminState";
            chkAdminState.Size = new Size(124, 24);
            chkAdminState.TabIndex = 2;
            chkAdminState.Text = "Enable Admin";
            chkAdminState.UseVisualStyleBackColor = true;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F);
            label2.Location = new Point(29, 176);
            label2.Name = "label2";
            label2.Size = new Size(165, 28);
            label2.TabIndex = 3;
            label2.Text = "External Network:";
            // 
            // cbExternalNetwork
            // 
            cbExternalNetwork.FormattingEnabled = true;
            cbExternalNetwork.Location = new Point(31, 219);
            cbExternalNetwork.Name = "cbExternalNetwork";
            cbExternalNetwork.Size = new Size(323, 28);
            cbExternalNetwork.TabIndex = 4;
            // 
            // btnCreateRouter
            // 
            btnCreateRouter.Location = new Point(29, 279);
            btnCreateRouter.Name = "btnCreateRouter";
            btnCreateRouter.Size = new Size(128, 37);
            btnCreateRouter.TabIndex = 5;
            btnCreateRouter.Text = "Create Router";
            btnCreateRouter.UseVisualStyleBackColor = true;
            btnCreateRouter.Click += btnCreateRouter_Click_1;
            // 
            // CreateRouter
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(406, 374);
            Controls.Add(btnCreateRouter);
            Controls.Add(cbExternalNetwork);
            Controls.Add(label2);
            Controls.Add(chkAdminState);
            Controls.Add(txtRouterName);
            Controls.Add(label1);
            Name = "CreateRouter";
            Text = "CreateRouter";
            Load += CreateRouter_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtRouterName;
        private CheckBox chkAdminState;
        private Label label2;
        private ComboBox cbExternalNetwork;
        private Button btnCreateRouter;
    }
}