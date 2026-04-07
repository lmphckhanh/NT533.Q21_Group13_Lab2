namespace NT533.Q21_Group13_Lab2
{
    partial class Login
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
            L_OS = new Label();
            TB_Name = new TextBox();
            TB_Pass = new TextBox();
            L_Name = new Label();
            L_Pass = new Label();
            B_Login = new Button();
            P_L_OS = new Panel();
            P_B_Login = new Panel();
            P_TB_LB_Login = new Panel();
            P_L_OS.SuspendLayout();
            P_B_Login.SuspendLayout();
            P_TB_LB_Login.SuspendLayout();
            SuspendLayout();
            // 
            // L_OS
            // 
            L_OS.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            L_OS.AutoSize = true;
            L_OS.Font = new Font("Microsoft Sans Serif", 30F);
            L_OS.Location = new Point(584, 52);
            L_OS.Margin = new Padding(5, 0, 5, 0);
            L_OS.Name = "L_OS";
            L_OS.Size = new Size(326, 69);
            L_OS.TabIndex = 0;
            L_OS.Text = "OpenStack";
            L_OS.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // TB_Name
            // 
            TB_Name.Font = new Font("Microsoft Sans Serif", 16F);
            TB_Name.Location = new Point(739, 172);
            TB_Name.Margin = new Padding(5, 6, 5, 6);
            TB_Name.Multiline = true;
            TB_Name.Name = "TB_Name";
            TB_Name.Size = new Size(498, 55);
            TB_Name.TabIndex = 1;
            TB_Name.Text = "23520768";
            // 
            // TB_Pass
            // 
            TB_Pass.Font = new Font("Microsoft Sans Serif", 16F);
            TB_Pass.Location = new Point(739, 325);
            TB_Pass.Margin = new Padding(5, 6, 5, 6);
            TB_Pass.Name = "TB_Pass";
            TB_Pass.PasswordChar = '*';
            TB_Pass.Size = new Size(498, 44);
            TB_Pass.TabIndex = 2;
            TB_Pass.Text = "Lekhoi@12102005";
            TB_Pass.UseSystemPasswordChar = true;
            // 
            // L_Name
            // 
            L_Name.AutoSize = true;
            L_Name.Font = new Font("Microsoft Sans Serif", 20F);
            L_Name.Location = new Point(324, 172);
            L_Name.Margin = new Padding(5, 0, 5, 0);
            L_Name.Name = "L_Name";
            L_Name.Size = new Size(203, 46);
            L_Name.TabIndex = 3;
            L_Name.Text = "Username";
            // 
            // L_Pass
            // 
            L_Pass.AutoSize = true;
            L_Pass.Font = new Font("Microsoft Sans Serif", 20F);
            L_Pass.Location = new Point(324, 325);
            L_Pass.Margin = new Padding(5, 0, 5, 0);
            L_Pass.Name = "L_Pass";
            L_Pass.Size = new Size(196, 46);
            L_Pass.TabIndex = 4;
            L_Pass.Text = "Password";
            // 
            // B_Login
            // 
            B_Login.Font = new Font("Microsoft Sans Serif", 16F);
            B_Login.Location = new Point(674, 42);
            B_Login.Margin = new Padding(5, 6, 5, 6);
            B_Login.Name = "B_Login";
            B_Login.Size = new Size(211, 110);
            B_Login.TabIndex = 5;
            B_Login.Text = "Login";
            B_Login.UseVisualStyleBackColor = true;
            B_Login.Click += B_Login_Click;
            // 
            // P_L_OS
            // 
            P_L_OS.Controls.Add(L_OS);
            P_L_OS.Dock = DockStyle.Top;
            P_L_OS.Location = new Point(0, 0);
            P_L_OS.Margin = new Padding(5, 6, 5, 6);
            P_L_OS.Name = "P_L_OS";
            P_L_OS.Size = new Size(1574, 192);
            P_L_OS.TabIndex = 6;
            // 
            // P_B_Login
            // 
            P_B_Login.Controls.Add(B_Login);
            P_B_Login.Dock = DockStyle.Bottom;
            P_B_Login.Location = new Point(0, 772);
            P_B_Login.Margin = new Padding(5, 6, 5, 6);
            P_B_Login.Name = "P_B_Login";
            P_B_Login.Size = new Size(1574, 192);
            P_B_Login.TabIndex = 7;
            // 
            // P_TB_LB_Login
            // 
            P_TB_LB_Login.Controls.Add(TB_Pass);
            P_TB_LB_Login.Controls.Add(TB_Name);
            P_TB_LB_Login.Controls.Add(L_Pass);
            P_TB_LB_Login.Controls.Add(L_Name);
            P_TB_LB_Login.Dock = DockStyle.Fill;
            P_TB_LB_Login.Location = new Point(0, 192);
            P_TB_LB_Login.Margin = new Padding(5, 6, 5, 6);
            P_TB_LB_Login.Name = "P_TB_LB_Login";
            P_TB_LB_Login.Size = new Size(1574, 580);
            P_TB_LB_Login.TabIndex = 8;
            // 
            // Login
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1574, 964);
            Controls.Add(P_TB_LB_Login);
            Controls.Add(P_B_Login);
            Controls.Add(P_L_OS);
            Margin = new Padding(5, 6, 5, 6);
            Name = "Login";
            Text = "Login";
            P_L_OS.ResumeLayout(false);
            P_L_OS.PerformLayout();
            P_B_Login.ResumeLayout(false);
            P_TB_LB_Login.ResumeLayout(false);
            P_TB_LB_Login.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Label L_OS;
        private System.Windows.Forms.TextBox TB_Name;
        private System.Windows.Forms.TextBox TB_Pass;
        private System.Windows.Forms.Label L_Name;
        private System.Windows.Forms.Label L_Pass;
        private System.Windows.Forms.Button B_Login;
        private System.Windows.Forms.Panel P_L_OS;
        private System.Windows.Forms.Panel P_B_Login;
        private System.Windows.Forms.Panel P_TB_LB_Login;
    }
}

