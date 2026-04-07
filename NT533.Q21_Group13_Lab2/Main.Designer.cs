namespace NT533.Q21_Group13_Lab2
{
    partial class Main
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
            Btn_Cau1 = new Button();
            Btn_Cau2 = new Button();
            button3 = new Button();
            button4 = new Button();
            button5 = new Button();
            button6 = new Button();
            button7 = new Button();
            button8 = new Button();
            B_Token = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 25F);
            label1.Location = new Point(329, 27);
            label1.Name = "label1";
            label1.Size = new Size(114, 57);
            label1.TabIndex = 0;
            label1.Text = "Lab2";
            // 
            // Btn_Cau1
            // 
            Btn_Cau1.Location = new Point(45, 103);
            Btn_Cau1.Name = "Btn_Cau1";
            Btn_Cau1.Size = new Size(128, 47);
            Btn_Cau1.TabIndex = 1;
            Btn_Cau1.Text = "Câu 1";
            Btn_Cau1.UseVisualStyleBackColor = true;
            Btn_Cau1.Click += Btn_Cau1_Click;
            // 
            // Btn_Cau2
            // 
            Btn_Cau2.Location = new Point(236, 103);
            Btn_Cau2.Name = "Btn_Cau2";
            Btn_Cau2.Size = new Size(128, 47);
            Btn_Cau2.TabIndex = 2;
            Btn_Cau2.Text = "Câu 2";
            Btn_Cau2.UseVisualStyleBackColor = true;
            Btn_Cau2.Click += Btn_Cau2_Click;
            // 
            // button3
            // 
            button3.Location = new Point(444, 103);
            button3.Name = "button3";
            button3.Size = new Size(128, 47);
            button3.TabIndex = 3;
            button3.Text = "Câu 3";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // button4
            // 
            button4.Location = new Point(639, 103);
            button4.Name = "button4";
            button4.Size = new Size(128, 47);
            button4.TabIndex = 4;
            button4.Text = "Câu 4";
            button4.UseVisualStyleBackColor = true;
            button4.Click += button4_Click;
            // 
            // button5
            // 
            button5.Location = new Point(45, 240);
            button5.Name = "button5";
            button5.Size = new Size(128, 47);
            button5.TabIndex = 5;
            button5.Text = "Câu 5";
            button5.UseVisualStyleBackColor = true;
            button5.Click += button5_Click;
            // 
            // button6
            // 
            button6.Location = new Point(236, 240);
            button6.Name = "button6";
            button6.Size = new Size(128, 47);
            button6.TabIndex = 6;
            button6.Text = "Câu 6";
            button6.UseVisualStyleBackColor = true;
            button6.Click += button6_Click;
            // 
            // button7
            // 
            button7.Location = new Point(444, 240);
            button7.Name = "button7";
            button7.Size = new Size(128, 47);
            button7.TabIndex = 7;
            button7.Text = "button7";
            button7.UseVisualStyleBackColor = true;
            // 
            // button8
            // 
            button8.Location = new Point(639, 240);
            button8.Name = "button8";
            button8.Size = new Size(128, 47);
            button8.TabIndex = 8;
            button8.Text = "button8";
            button8.UseVisualStyleBackColor = true;
            // 
            // B_Token
            // 
            B_Token.Location = new Point(329, 347);
            B_Token.Name = "B_Token";
            B_Token.Size = new Size(128, 47);
            B_Token.TabIndex = 9;
            B_Token.Text = "Lấy Token";
            B_Token.UseVisualStyleBackColor = true;
            B_Token.Click += button9_Click;
            // 
            // Main
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(B_Token);
            Controls.Add(button8);
            Controls.Add(button7);
            Controls.Add(button6);
            Controls.Add(button5);
            Controls.Add(button4);
            Controls.Add(button3);
            Controls.Add(Btn_Cau2);
            Controls.Add(Btn_Cau1);
            Controls.Add(label1);
            Name = "Main";
            Text = "Main";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button Btn_Cau1;
        private Button Btn_Cau2;
        private Button button3;
        private Button button4;
        private Button button5;
        private Button button6;
        private Button button7;
        private Button button8;
        private Button B_Token;
    }
}