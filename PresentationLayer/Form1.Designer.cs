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
            this.grpBoxReport = new System.Windows.Forms.GroupBox();
            this.lblSummary = new System.Windows.Forms.Label();
            this.btnCloseReport = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.grpBoxReport.SuspendLayout();
            this.SuspendLayout();
            // 
            // lbl_Id
            // 
            this.lbl_Id.AutoSize = true;
            this.lbl_Id.Location = new System.Drawing.Point(4, 52);
            this.lbl_Id.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbl_Id.Name = "lbl_Id";
            this.lbl_Id.Size = new System.Drawing.Size(18, 13);
            this.lbl_Id.TabIndex = 0;
            this.lbl_Id.Text = "ID";
            // 
            // lbl_Name
            // 
            this.lbl_Name.AutoSize = true;
            this.lbl_Name.Location = new System.Drawing.Point(4, 101);
            this.lbl_Name.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbl_Name.Name = "lbl_Name";
            this.lbl_Name.Size = new System.Drawing.Size(35, 13);
            this.lbl_Name.TabIndex = 1;
            this.lbl_Name.Text = "Name";
            // 
            // lbl_Age
            // 
            this.lbl_Age.AutoSize = true;
            this.lbl_Age.Location = new System.Drawing.Point(4, 149);
            this.lbl_Age.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbl_Age.Name = "lbl_Age";
            this.lbl_Age.Size = new System.Drawing.Size(26, 13);
            this.lbl_Age.TabIndex = 2;
            this.lbl_Age.Text = "Age";
            // 
            // lbl_power
            // 
            this.lbl_power.AutoSize = true;
            this.lbl_power.Location = new System.Drawing.Point(4, 198);
            this.lbl_power.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbl_power.Name = "lbl_power";
            this.lbl_power.Size = new System.Drawing.Size(64, 13);
            this.lbl_power.TabIndex = 3;
            this.lbl_power.Text = "Superpower";
            // 
            // lbl_Score
            // 
            this.lbl_Score.AutoSize = true;
            this.lbl_Score.Location = new System.Drawing.Point(4, 247);
            this.lbl_Score.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbl_Score.Name = "lbl_Score";
            this.lbl_Score.Size = new System.Drawing.Size(90, 13);
            this.lbl_Score.TabIndex = 4;
            this.lbl_Score.Text = "Hero Exam Score";
            // 
            // tb_Exam_Score
            // 
            this.tb_Exam_Score.Location = new System.Drawing.Point(98, 244);
            this.tb_Exam_Score.Margin = new System.Windows.Forms.Padding(2);
            this.tb_Exam_Score.Name = "tb_Exam_Score";
            this.tb_Exam_Score.Size = new System.Drawing.Size(155, 20);
            this.tb_Exam_Score.TabIndex = 5;
            // 
            // tb_Superpower
            // 
            this.tb_Superpower.Location = new System.Drawing.Point(98, 195);
            this.tb_Superpower.Margin = new System.Windows.Forms.Padding(2);
            this.tb_Superpower.Name = "tb_Superpower";
            this.tb_Superpower.Size = new System.Drawing.Size(155, 20);
            this.tb_Superpower.TabIndex = 4;
            // 
            // tb_Age
            // 
            this.tb_Age.Location = new System.Drawing.Point(98, 146);
            this.tb_Age.Margin = new System.Windows.Forms.Padding(2);
            this.tb_Age.Name = "tb_Age";
            this.tb_Age.Size = new System.Drawing.Size(155, 20);
            this.tb_Age.TabIndex = 3;
            // 
            // tb_Name
            // 
            this.tb_Name.Location = new System.Drawing.Point(98, 98);
            this.tb_Name.Margin = new System.Windows.Forms.Padding(2);
            this.tb_Name.Name = "tb_Name";
            this.tb_Name.Size = new System.Drawing.Size(155, 20);
            this.tb_Name.TabIndex = 2;
            // 
            // tb_Id
            // 
            this.tb_Id.Location = new System.Drawing.Point(98, 49);
            this.tb_Id.Margin = new System.Windows.Forms.Padding(2);
            this.tb_Id.Name = "tb_Id";
            this.tb_Id.Size = new System.Drawing.Size(82, 20);
            this.tb_Id.TabIndex = 1;
            // 
            // btn_Add
            // 
            this.btn_Add.Enabled = false;
            this.btn_Add.Location = new System.Drawing.Point(140, 268);
            this.btn_Add.Margin = new System.Windows.Forms.Padding(2);
            this.btn_Add.Name = "btn_Add";
            this.btn_Add.Size = new System.Drawing.Size(113, 49);
            this.btn_Add.TabIndex = 6;
            this.btn_Add.Text = "Add Hero";
            this.btn_Add.UseVisualStyleBackColor = true;
            this.btn_Add.Click += new System.EventHandler(this.btn_Add_Hero_Click);
            // 
            // dataGridView1
            // 
            this.dataGridView1.BackgroundColor = System.Drawing.SystemColors.ActiveCaption;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(257, 11);
            this.dataGridView1.Margin = new System.Windows.Forms.Padding(2);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView1.Size = new System.Drawing.Size(755, 402);
            this.dataGridView1.TabIndex = 8;
            // 
            // btn_view_heroes
            // 
            this.btn_view_heroes.Location = new System.Drawing.Point(7, 268);
            this.btn_view_heroes.Margin = new System.Windows.Forms.Padding(2);
            this.btn_view_heroes.Name = "btn_view_heroes";
            this.btn_view_heroes.Size = new System.Drawing.Size(113, 49);
            this.btn_view_heroes.TabIndex = 7;
            this.btn_view_heroes.Text = "View Heroes";
            this.btn_view_heroes.UseVisualStyleBackColor = true;
            this.btn_view_heroes.Click += new System.EventHandler(this.btn_view_heroes_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::PRG_282_Project_.Properties.Resources.rickroll_rick;
            this.pictureBox1.Location = new System.Drawing.Point(412, 58);
            this.pictureBox1.Margin = new System.Windows.Forms.Padding(2);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(165, 212);
            this.pictureBox1.TabIndex = 15;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Visible = false;
            // 
            // btnNextAvailable
            // 
            this.btnNextAvailable.Enabled = false;
            this.btnNextAvailable.Location = new System.Drawing.Point(185, 38);
            this.btnNextAvailable.Name = "btnNextAvailable";
            this.btnNextAvailable.Size = new System.Drawing.Size(67, 41);
            this.btnNextAvailable.TabIndex = 16;
            this.btnNextAvailable.Text = "Next Available";
            this.btnNextAvailable.UseVisualStyleBackColor = true;
            this.btnNextAvailable.Click += new System.EventHandler(this.btnNextAvailable_Click);
            // 
            // btnGenReport
            // 
            this.btnGenReport.Enabled = false;
            this.btnGenReport.Location = new System.Drawing.Point(8, 377);
            this.btnGenReport.Name = "btnGenReport";
            this.btnGenReport.Size = new System.Drawing.Size(245, 36);
            this.btnGenReport.TabIndex = 18;
            this.btnGenReport.Text = "Generate Report";
            this.btnGenReport.UseVisualStyleBackColor = true;
            this.btnGenReport.Click += new System.EventHandler(this.btnGenReport_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.Enabled = false;
            this.btnDelete.Location = new System.Drawing.Point(140, 322);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(113, 49);
            this.btnDelete.TabIndex = 19;
            this.btnDelete.Text = "Delete Hero";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnUpdate
            // 
            this.btnUpdate.Enabled = false;
            this.btnUpdate.Location = new System.Drawing.Point(8, 322);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(113, 49);
            this.btnUpdate.TabIndex = 20;
            this.btnUpdate.Text = "Update Hero";
            this.btnUpdate.UseVisualStyleBackColor = true;
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.label1.Location = new System.Drawing.Point(4, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(224, 20);
            this.label1.TabIndex = 17;
            this.label1.Text = "Please enter hero details here:";
            // 
            // grpBoxReport
            // 
            this.grpBoxReport.Controls.Add(this.btnCloseReport);
            this.grpBoxReport.Controls.Add(this.lblSummary);
            this.grpBoxReport.Location = new System.Drawing.Point(1017, 9);
            this.grpBoxReport.Name = "grpBoxReport";
            this.grpBoxReport.Size = new System.Drawing.Size(159, 404);
            this.grpBoxReport.TabIndex = 21;
            this.grpBoxReport.TabStop = false;
            this.grpBoxReport.Text = "Summary Report";
            this.grpBoxReport.Visible = false;
            // 
            // lblSummary
            // 
            this.lblSummary.AutoSize = true;
            this.lblSummary.Location = new System.Drawing.Point(6, 16);
            this.lblSummary.Name = "lblSummary";
            this.lblSummary.Size = new System.Drawing.Size(0, 13);
            this.lblSummary.TabIndex = 0;
            // 
            // btnCloseReport
            // 
            this.btnCloseReport.Location = new System.Drawing.Point(64, 375);
            this.btnCloseReport.Name = "btnCloseReport";
            this.btnCloseReport.Size = new System.Drawing.Size(89, 23);
            this.btnCloseReport.TabIndex = 1;
            this.btnCloseReport.Text = "Close Report";
            this.btnCloseReport.UseVisualStyleBackColor = true;
            this.btnCloseReport.Click += new System.EventHandler(this.btnCloseReport_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1022, 423);
            this.Controls.Add(this.grpBoxReport);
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
            this.Margin = new System.Windows.Forms.Padding(2);
            this.MaximumSize = new System.Drawing.Size(1204, 462);
            this.MinimumSize = new System.Drawing.Size(1038, 462);
            this.Name = "Form1";
            this.Text = "One Kick Heroes Academy Superhero Database System";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.grpBoxReport.ResumeLayout(false);
            this.grpBoxReport.PerformLayout();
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
        private System.Windows.Forms.GroupBox grpBoxReport;
        private System.Windows.Forms.Label lblSummary;
        private System.Windows.Forms.Button btnCloseReport;
    }
}

