using System;

namespace PRG_282_Project_
{
    partial class Form1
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
            this.lbl_Id = new System.Windows.Forms.Label();
            this.lbl_Name = new System.Windows.Forms.Label();
            this.lbl_Age = new System.Windows.Forms.Label();
            this.lbl_power = new System.Windows.Forms.Label();
            this.lbl_Score = new System.Windows.Forms.Label();
            this.tb_Exam_Score = new System.Windows.Forms.TextBox();
            this.tb_Superpower = new System.Windows.Forms.TextBox();
            this.tb_Age = new System.Windows.Forms.TextBox();
            this.tb_Name = new System.Windows.Forms.TextBox();
            this.tb_Id = new System.Windows.Forms.TextBox();
            this.btn_Add = new System.Windows.Forms.Button();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.btn_view_heroes = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // lbl_Id
            // 
            this.lbl_Id.AutoSize = true;
            this.lbl_Id.Location = new System.Drawing.Point(12, 60);
            this.lbl_Id.Name = "lbl_Id";
            this.lbl_Id.Size = new System.Drawing.Size(20, 16);
            this.lbl_Id.TabIndex = 0;
            this.lbl_Id.Text = "ID";
            // 
            // lbl_Name
            // 
            this.lbl_Name.AutoSize = true;
            this.lbl_Name.Location = new System.Drawing.Point(12, 120);
            this.lbl_Name.Name = "lbl_Name";
            this.lbl_Name.Size = new System.Drawing.Size(44, 16);
            this.lbl_Name.TabIndex = 1;
            this.lbl_Name.Text = "Name";
            // 
            // lbl_Age
            // 
            this.lbl_Age.AutoSize = true;
            this.lbl_Age.Location = new System.Drawing.Point(12, 180);
            this.lbl_Age.Name = "lbl_Age";
            this.lbl_Age.Size = new System.Drawing.Size(32, 16);
            this.lbl_Age.TabIndex = 2;
            this.lbl_Age.Text = "Age";
            // 
            // lbl_power
            // 
            this.lbl_power.AutoSize = true;
            this.lbl_power.Location = new System.Drawing.Point(12, 240);
            this.lbl_power.Name = "lbl_power";
            this.lbl_power.Size = new System.Drawing.Size(80, 16);
            this.lbl_power.TabIndex = 3;
            this.lbl_power.Text = "Superpower";
            // 
            // lbl_Score
            // 
            this.lbl_Score.AutoSize = true;
            this.lbl_Score.Location = new System.Drawing.Point(12, 300);
            this.lbl_Score.Name = "lbl_Score";
            this.lbl_Score.Size = new System.Drawing.Size(113, 16);
            this.lbl_Score.TabIndex = 4;
            this.lbl_Score.Text = "Hero Exam Score";
            // 
            // tb_Exam_Score
            // 
            this.tb_Exam_Score.Location = new System.Drawing.Point(130, 300);
            this.tb_Exam_Score.Name = "tb_Exam_Score";
            this.tb_Exam_Score.Size = new System.Drawing.Size(140, 22);
            this.tb_Exam_Score.TabIndex = 5;
            // 
            // tb_Superpower
            // 
            this.tb_Superpower.Location = new System.Drawing.Point(130, 240);
            this.tb_Superpower.Name = "tb_Superpower";
            this.tb_Superpower.Size = new System.Drawing.Size(140, 22);
            this.tb_Superpower.TabIndex = 6;
            // 
            // tb_Age
            // 
            this.tb_Age.Location = new System.Drawing.Point(130, 180);
            this.tb_Age.Name = "tb_Age";
            this.tb_Age.Size = new System.Drawing.Size(140, 22);
            this.tb_Age.TabIndex = 7;
            // 
            // tb_Name
            // 
            this.tb_Name.Location = new System.Drawing.Point(130, 120);
            this.tb_Name.Name = "tb_Name";
            this.tb_Name.Size = new System.Drawing.Size(140, 22);
            this.tb_Name.TabIndex = 8;
            // 
            // tb_Id
            // 
            this.tb_Id.Location = new System.Drawing.Point(130, 60);
            this.tb_Id.Name = "tb_Id";
            this.tb_Id.Size = new System.Drawing.Size(140, 22);
            this.tb_Id.TabIndex = 10;
            // 
            // btn_Add
            // 
            this.btn_Add.Location = new System.Drawing.Point(1, 353);
            this.btn_Add.Name = "btn_Add";
            this.btn_Add.Size = new System.Drawing.Size(124, 60);
            this.btn_Add.TabIndex = 12;
            this.btn_Add.Text = "Add Hero";
            this.btn_Add.UseVisualStyleBackColor = true;
            this.btn_Add.Click += new System.EventHandler(this.btn_Add_Hero_Click);
            // 
            // dataGridView1
            // 
            this.dataGridView1.BackgroundColor = System.Drawing.SystemColors.ActiveCaption;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(343, 12);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(1166, 426);
            this.dataGridView1.TabIndex = 13;
            // 
            // btn_view_heroes
            // 
            this.btn_view_heroes.Location = new System.Drawing.Point(166, 353);
            this.btn_view_heroes.Name = "btn_view_heroes";
            this.btn_view_heroes.Size = new System.Drawing.Size(124, 60);
            this.btn_view_heroes.TabIndex = 14;
            this.btn_view_heroes.Text = "View Heroes";
            this.btn_view_heroes.UseVisualStyleBackColor = true;
            this.btn_view_heroes.Click += new System.EventHandler(this.btn_view_heroes_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::PRG_282_Project_.Properties.Resources.rickroll_rick;
            this.pictureBox1.Location = new System.Drawing.Point(550, 71);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(220, 261);
            this.pictureBox1.TabIndex = 15;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Visible = false;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1485, 450);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.btn_view_heroes);
            this.Controls.Add(this.btn_Add);
            this.Controls.Add(this.tb_Id);
            this.Controls.Add(this.tb_Name);
            this.Controls.Add(this.tb_Age);
            this.Controls.Add(this.tb_Superpower);
            this.Controls.Add(this.tb_Exam_Score);
            this.Controls.Add(this.lbl_Score);
            this.Controls.Add(this.lbl_power);
            this.Controls.Add(this.lbl_Age);
            this.Controls.Add(this.lbl_Name);
            this.Controls.Add(this.lbl_Id);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

     

        #endregion

        private System.Windows.Forms.Label lbl_Id;
        private System.Windows.Forms.Label lbl_Name;
        private System.Windows.Forms.Label lbl_Age;
        private System.Windows.Forms.Label lbl_power;
        private System.Windows.Forms.Label lbl_Score;
        private System.Windows.Forms.TextBox tb_Exam_Score;
        private System.Windows.Forms.TextBox tb_Superpower;
        private System.Windows.Forms.TextBox tb_Age;
        private System.Windows.Forms.TextBox tb_Name;
        private System.Windows.Forms.TextBox tb_Id;
        private System.Windows.Forms.Button btn_Add;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button btn_view_heroes;
        private System.Windows.Forms.PictureBox pictureBox1;
    }
}

