namespace NT533.Q21_Group13_Lab2.BaiTapLab2.Cau4
{
    partial class InstanceDashboard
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
            this.btnListInstance = new System.Windows.Forms.Button();
            this.btnCreateInstance = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // btnListInstance
            // 
            this.btnListInstance.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnListInstance.Location = new System.Drawing.Point(50, 100);
            this.btnListInstance.Name = "btnListInstance";
            this.btnListInstance.Size = new System.Drawing.Size(200, 40);
            this.btnListInstance.TabIndex = 0;
            this.btnListInstance.Text = "Liệt kê Instance";
            this.btnListInstance.UseVisualStyleBackColor = true;
            this.btnListInstance.Click += new System.EventHandler(this.btnListInstance_Click);
            // 
            // btnCreateInstance
            // 
            this.btnCreateInstance.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCreateInstance.Location = new System.Drawing.Point(50, 160);
            this.btnCreateInstance.Name = "btnCreateInstance";
            this.btnCreateInstance.Size = new System.Drawing.Size(200, 40);
            this.btnCreateInstance.TabIndex = 1;
            this.btnCreateInstance.Text = "Tạo Instance mới";
            this.btnCreateInstance.UseVisualStyleBackColor = true;
            this.btnCreateInstance.Click += new System.EventHandler(this.btnCreateInstance_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(70, 30);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(158, 24);
            this.label1.TabIndex = 2;
            this.label1.Text = "Quản lý Instance";
            // 
            // InstanceDashboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(300, 250);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnCreateInstance);
            this.Controls.Add(this.btnListInstance);
            this.Name = "InstanceDashboard";
            this.Text = "Câu 4 - Quản lý Instance";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnListInstance;
        private System.Windows.Forms.Button btnCreateInstance;
        private System.Windows.Forms.Label label1;
    }
}
