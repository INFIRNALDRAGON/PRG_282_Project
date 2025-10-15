using PRG_282_Project_.DataLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using PRG_282_Project_.PresentationLayer;
using PRG_282_Project_.DataLayer;
using System.Threading;
//using PRG_282_Project_.BusinessLayer;

namespace PRG_282_Project_
{
  
    public partial class Form1 : Form
    {
        public string File_Name = "HeroData.txt";
        DataTable dt = new DataTable();
        public Form1()
        {
            InitializeComponent();
            
            dt.Columns.Add("ID", typeof(int));
            dt.Columns.Add("Name", typeof(string));
            dt.Columns.Add("Age", typeof(string));
            dt.Columns.Add("Superpower", typeof(string));
            dt.Columns.Add("Exam Score", typeof(string));
            dt.Columns.Add("Rank", typeof(char));
            dt.Columns.Add("Threat Level", typeof(string));
            dataGridView1.DataSource = dt;
            

        }

        private void btn_Add_Hero_Click(object sender, EventArgs e)
        {
            
            //ADD Hero Code

            //Capture data from mform into variables

            int ID = int.Parse(tb_Id.Text);
            string Name = tb_Name.Text;
            int Age = int.Parse(tb_Age.Text);
            string Superpower= tb_Superpower.Text;
            int Exam_Score = int.Parse(tb_Exam_Score.Text);
            

            Add_Hero Adder = new Add_Hero();

            Adder.HeroAdd(ID,Name,Age,Superpower,Exam_Score);
            MessageBox.Show("Hero Added");


            FileStream fs = new FileStream(File_Name, FileMode.Append, FileAccess.Write);
            StreamWriter sw = new StreamWriter(fs);

            foreach(Hero hero in Adder.Heroes)
            {
                sw.WriteLine($"{hero.ID}%{hero.Name}%{hero.Age}%{hero.Superpower}%{hero.Hero_Exam_Score}%{hero.Rank}%{hero.Threat_Level}");
                
            }


           tb_Id.Clear();
           tb_Name.Clear();
           tb_Age.Clear();
           tb_Superpower.Clear();
           tb_Exam_Score.Clear();

            sw.Close();
            fs.Close();

        }
  

        private void btn_view_heroes_Click(object sender, EventArgs e)
        {
            if (File.Exists(File_Name))
            {
                
                using (StreamReader sr = new StreamReader(File_Name))
                {
                    string newline;
                    while ((newline = sr.ReadLine()) != null)
                    {
                        DataRow dr = dt.NewRow();
                        string[] values = newline.Split('%');
                        for (int i = 0; i < values.Length; i++)
                        {
                            dr[i] = values[i];
                        }
                        dt.Rows.Add(dr);
                    }
                    sr.Close();

                }
                MessageBox.Show("Data Loaded succesfully");
                
            }
           
        }

        public async void NothingToSee()
        { 
            pictureBox1.Visible = true;
            dataGridView1.SendToBack();
            await Task.Delay(2500);
            dataGridView1.BringToFront();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            NothingToSee();
        }

        
       

    }
}

