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
            this.btnNextAvailable = new System.Windows.Forms.Button();
            this.btnGenReport = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // lbl_Id
            // 
            this.lbl_Id.AutoSize = true;
            this.lbl_Id.Location = new System.Drawing.Point(5, 64);
            this.lbl_Id.Name = "lbl_Id";
            this.lbl_Id.Size = new System.Drawing.Size(20, 16);
            this.lbl_Id.TabIndex = 0;
            this.lbl_Id.Text = "ID";
            // 
            // lbl_Name
            // 
            this.lbl_Name.AutoSize = true;
            this.lbl_Name.Location = new System.Drawing.Point(5, 124);
            this.lbl_Name.Name = "lbl_Name";
            this.lbl_Name.Size = new System.Drawing.Size(44, 16);
            this.lbl_Name.TabIndex = 1;
            this.lbl_Name.Text = "Name";
            // 
            // lbl_Age
            // 
            this.lbl_Age.AutoSize = true;
            this.lbl_Age.Location = new System.Drawing.Point(5, 183);
            this.lbl_Age.Name = "lbl_Age";
            this.lbl_Age.Size = new System.Drawing.Size(32, 16);
            this.lbl_Age.TabIndex = 2;
            this.lbl_Age.Text = "Age";
            // 
            // lbl_power
            // 
            this.lbl_power.AutoSize = true;
            this.lbl_power.Location = new System.Drawing.Point(5, 244);
            this.lbl_power.Name = "lbl_power";
            this.lbl_power.Size = new System.Drawing.Size(80, 16);
            this.lbl_power.TabIndex = 3;
            this.lbl_power.Text = "Superpower";
            // 
            // lbl_Score
            // 
            this.lbl_Score.AutoSize = true;
            this.lbl_Score.Location = new System.Drawing.Point(5, 304);
            this.lbl_Score.Name = "lbl_Score";
            this.lbl_Score.Size = new System.Drawing.Size(113, 16);
            this.lbl_Score.TabIndex = 4;
            this.lbl_Score.Text = "Hero Exam Score";
            // 
            // tb_Exam_Score
            // 
            this.tb_Exam_Score.Location = new System.Drawing.Point(131, 300);
            this.tb_Exam_Score.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tb_Exam_Score.Name = "tb_Exam_Score";
            this.tb_Exam_Score.Size = new System.Drawing.Size(205, 22);
            this.tb_Exam_Score.TabIndex = 5;
            // 
            // tb_Superpower
            // 
            this.tb_Superpower.Location = new System.Drawing.Point(131, 240);
            this.tb_Superpower.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tb_Superpower.Name = "tb_Superpower";
            this.tb_Superpower.Size = new System.Drawing.Size(205, 22);
            this.tb_Superpower.TabIndex = 4;
            // 
            // tb_Age
            // 
            this.tb_Age.Location = new System.Drawing.Point(131, 180);
            this.tb_Age.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tb_Age.Name = "tb_Age";
            this.tb_Age.Size = new System.Drawing.Size(205, 22);
            this.tb_Age.TabIndex = 3;
            // 
            // tb_Name
            // 
            this.tb_Name.Location = new System.Drawing.Point(131, 121);
            this.tb_Name.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tb_Name.Name = "tb_Name";
            this.tb_Name.Size = new System.Drawing.Size(205, 22);
            this.tb_Name.TabIndex = 2;
            // 
            // tb_Id
            // 
            this.tb_Id.Location = new System.Drawing.Point(131, 60);
            this.tb_Id.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tb_Id.Name = "tb_Id";
            this.tb_Id.Size = new System.Drawing.Size(108, 22);
            this.tb_Id.TabIndex = 1;
            // 
            // btn_Add
            // 
            this.btn_Add.Location = new System.Drawing.Point(187, 330);
            this.btn_Add.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btn_Add.Name = "btn_Add";
            this.btn_Add.Size = new System.Drawing.Size(151, 60);
            this.btn_Add.TabIndex = 6;
            this.btn_Add.Text = "Add Hero";
            this.btn_Add.UseVisualStyleBackColor = true;
            this.btn_Add.Click += new System.EventHandler(this.btn_Add_Hero_Click);
            // 
            // dataGridView1
            // 
            this.dataGridView1.BackgroundColor = System.Drawing.SystemColors.ActiveCaption;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(343, 14);
            this.dataGridView1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView1.Size = new System.Drawing.Size(1007, 495);
            this.dataGridView1.TabIndex = 8;
            // 
            // btn_view_heroes
            // 
            this.btn_view_heroes.Location = new System.Drawing.Point(9, 330);
            this.btn_view_heroes.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btn_view_heroes.Name = "btn_view_heroes";
            this.btn_view_heroes.Size = new System.Drawing.Size(151, 60);
            this.btn_view_heroes.TabIndex = 7;
            this.btn_view_heroes.Text = "View Heroes";
            this.btn_view_heroes.UseVisualStyleBackColor = true;
            this.btn_view_heroes.Click += new System.EventHandler(this.btn_view_heroes_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::PRG_282_Project_.Properties.Resources.rickroll_rick;
            this.pictureBox1.Location = new System.Drawing.Point(549, 71);
            this.pictureBox1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(220, 261);
            this.pictureBox1.TabIndex = 15;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Visible = false;
            // 
            // btnNextAvailable
            // 
            this.btnNextAvailable.Location = new System.Drawing.Point(247, 47);
            this.btnNextAvailable.Margin = new System.Windows.Forms.Padding(4);
            this.btnNextAvailable.Name = "btnNextAvailable";
            this.btnNextAvailable.Size = new System.Drawing.Size(89, 50);
            this.btnNextAvailable.TabIndex = 16;
            this.btnNextAvailable.Text = "Next Available";
            this.btnNextAvailable.UseVisualStyleBackColor = true;
            this.btnNextAvailable.Click += new System.EventHandler(this.btnNextAvailable_Click);
            // 
            // btnGenReport
            // 
            this.btnGenReport.Location = new System.Drawing.Point(11, 464);
            this.btnGenReport.Margin = new System.Windows.Forms.Padding(4);
            this.btnGenReport.Name = "btnGenReport";
            this.btnGenReport.Size = new System.Drawing.Size(327, 44);
            this.btnGenReport.TabIndex = 18;
            this.btnGenReport.Text = "Generate Report";
            this.btnGenReport.UseVisualStyleBackColor = true;
            this.btnGenReport.Click += new System.EventHandler(this.btnGenReport_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.Location = new System.Drawing.Point(187, 396);
            this.btnDelete.Margin = new System.Windows.Forms.Padding(4);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(151, 60);
            this.btnDelete.TabIndex = 19;
            this.btnDelete.Text = "Delete Hero";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnUpdate
            // 
            this.btnUpdate.Location = new System.Drawing.Point(11, 396);
            this.btnUpdate.Margin = new System.Windows.Forms.Padding(4);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(151, 60);
            this.btnUpdate.TabIndex = 20;
            this.btnUpdate.Text = "Update Hero";
            this.btnUpdate.UseVisualStyleBackColor = true;
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.label1.Location = new System.Drawing.Point(5, 11);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(276, 25);
            this.label1.TabIndex = 17;
            this.label1.Text = "Please enter hero details here:";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1363, 521);
            this.Controls.Add(this.btnUpdate);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnGenReport);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnNextAvailable);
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
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.MinimumSize = new System.Drawing.Size(1378, 488);
            this.Name = "Form1";
            this.Text = "Hero Database";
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
        private System.Windows.Forms.Button btnNextAvailable;
        private System.Windows.Forms.Button btnGenReport;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Label label1;
    }
}

