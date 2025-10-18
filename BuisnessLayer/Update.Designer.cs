namespace PRG_282_Project_.BuisnessLayer
{
    partial class Update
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
            this.tb_Name = new System.Windows.Forms.TextBox();
            this.tb_Age = new System.Windows.Forms.TextBox();
            this.tb_Superpower = new System.Windows.Forms.TextBox();
            this.tb_Exam_Score = new System.Windows.Forms.TextBox();
            this.lbl_Score = new System.Windows.Forms.Label();
            this.lbl_power = new System.Windows.Forms.Label();
            this.lbl_Age = new System.Windows.Forms.Label();
            this.lbl_Name = new System.Windows.Forms.Label();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // tb_Name
            // 
            this.tb_Name.Location = new System.Drawing.Point(140, 21);
            this.tb_Name.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tb_Name.Name = "tb_Name";
            this.tb_Name.Size = new System.Drawing.Size(205, 22);
            this.tb_Name.TabIndex = 7;
            // 
            // tb_Age
            // 
            this.tb_Age.Location = new System.Drawing.Point(140, 80);
            this.tb_Age.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tb_Age.Name = "tb_Age";
            this.tb_Age.Size = new System.Drawing.Size(205, 22);
            this.tb_Age.TabIndex = 9;
            // 
            // tb_Superpower
            // 
            this.tb_Superpower.Location = new System.Drawing.Point(140, 140);
            this.tb_Superpower.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tb_Superpower.Name = "tb_Superpower";
            this.tb_Superpower.Size = new System.Drawing.Size(205, 22);
            this.tb_Superpower.TabIndex = 11;
            // 
            // tb_Exam_Score
            // 
            this.tb_Exam_Score.Location = new System.Drawing.Point(140, 200);
            this.tb_Exam_Score.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tb_Exam_Score.Name = "tb_Exam_Score";
            this.tb_Exam_Score.Size = new System.Drawing.Size(205, 22);
            this.tb_Exam_Score.TabIndex = 13;
            // 
            // lbl_Score
            // 
            this.lbl_Score.AutoSize = true;
            this.lbl_Score.Location = new System.Drawing.Point(14, 204);
            this.lbl_Score.Name = "lbl_Score";
            this.lbl_Score.Size = new System.Drawing.Size(113, 16);
            this.lbl_Score.TabIndex = 12;
            this.lbl_Score.Text = "Hero Exam Score";
            // 
            // lbl_power
            // 
            this.lbl_power.AutoSize = true;
            this.lbl_power.Location = new System.Drawing.Point(14, 144);
            this.lbl_power.Name = "lbl_power";
            this.lbl_power.Size = new System.Drawing.Size(80, 16);
            this.lbl_power.TabIndex = 10;
            this.lbl_power.Text = "Superpower";
            // 
            // lbl_Age
            // 
            this.lbl_Age.AutoSize = true;
            this.lbl_Age.Location = new System.Drawing.Point(14, 83);
            this.lbl_Age.Name = "lbl_Age";
            this.lbl_Age.Size = new System.Drawing.Size(32, 16);
            this.lbl_Age.TabIndex = 8;
            this.lbl_Age.Text = "Age";
            // 
            // lbl_Name
            // 
            this.lbl_Name.AutoSize = true;
            this.lbl_Name.Location = new System.Drawing.Point(14, 24);
            this.lbl_Name.Name = "lbl_Name";
            this.lbl_Name.Size = new System.Drawing.Size(44, 16);
            this.lbl_Name.TabIndex = 6;
            this.lbl_Name.Text = "Name";
            // 
            // btnUpdate
            // 
            this.btnUpdate.Location = new System.Drawing.Point(17, 254);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(328, 23);
            this.btnUpdate.TabIndex = 14;
            this.btnUpdate.Text = "Update Hero";
            this.btnUpdate.UseVisualStyleBackColor = true;
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // Update
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(370, 316);
            this.Controls.Add(this.btnUpdate);
            this.Controls.Add(this.tb_Name);
            this.Controls.Add(this.tb_Age);
            this.Controls.Add(this.tb_Superpower);
            this.Controls.Add(this.tb_Exam_Score);
            this.Controls.Add(this.lbl_Score);
            this.Controls.Add(this.lbl_power);
            this.Controls.Add(this.lbl_Age);
            this.Controls.Add(this.lbl_Name);
            this.Name = "Update";
            this.Text = "Update";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox tb_Name;
        private System.Windows.Forms.TextBox tb_Age;
        private System.Windows.Forms.TextBox tb_Superpower;
        private System.Windows.Forms.TextBox tb_Exam_Score;
        private System.Windows.Forms.Label lbl_Score;
        private System.Windows.Forms.Label lbl_power;
        private System.Windows.Forms.Label lbl_Age;
        private System.Windows.Forms.Label lbl_Name;
        private System.Windows.Forms.Button btnUpdate;
    }
}