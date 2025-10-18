using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using PRG_282_Project_.DataLayer;
using PRG_282_Project_.PresentationLayer;

namespace PRG_282_Project_.BuisnessLayer
{
    public partial class Update : Form
    {
        // Property to receive the selected hero
        public Hero Hero { get; set; }
        string File_Name = "HeroData.txt";

        public Update()
        {
            InitializeComponent();
        }

        // Convenience constructor to prepare the form with existing hero data
        public Update(Hero hero) : this()
        {
            Hero = hero ?? throw new ArgumentNullException(nameof(hero));

            tb_Age.Text = hero.Age.ToString();
            tb_Name.Text = hero.Name;
            tb_Superpower.Text = hero.Superpower;
            tb_Exam_Score.Text = hero.Hero_Exam_Score.ToString();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            // Validate name
            var name = tb_Name.Text?.Trim();
            if (string.IsNullOrWhiteSpace(name) || name.Length < 3)
            {
                MessageBox.Show("Name must be at least 3 characters.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Validate age
            if (!int.TryParse(tb_Age.Text, out int age) || age < 18)
            {
                MessageBox.Show("Age must be a number and at least 18.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Validate superpower
            var superpower = tb_Superpower.Text?.Trim();
            if (string.IsNullOrWhiteSpace(superpower) || superpower.Length < 3)
            {
                MessageBox.Show("Superpower must be at least 3 characters.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Validate exam score
            if (!int.TryParse(tb_Exam_Score.Text, out int score) || score < 0 || score > 100)
            {
                MessageBox.Show("Exam score must be a number between 0 and 100.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }


            foreach (Hero hero in Add_Hero.Heroes)
            {
                if (Hero.ID == hero.ID)
                {
                    hero.Name = name;
                    hero.Age = age;
                    hero.Superpower = superpower;
                    hero.Hero_Exam_Score = score;


                    char rank;
                    string threat_level;

                    switch (score)
                    {
                        case int s when s < 41:
                            rank = 'C';
                            threat_level = "Pop Quiz (potential threat to an individual student)";
                            break;

                        case int s when s >= 41 && s < 61:
                            rank = 'B';
                            threat_level = "Group Project Gone Wrong (threat to a study group)";
                            break;

                        case int s when s >= 61 && s < 81:
                            rank = 'A';
                            threat_level = "Midterm Madness (threat to a department)";
                            break;

                        case int s when s >= 81:
                            rank = 'S';
                            threat_level = "Finals Week (threat to the entire academy)";
                            break;

                        default:
                            rank = 'X';
                            threat_level = "Error in Case Statement";
                            break;
                    }

                    hero.Rank = rank;
                    hero.Threat_Level = threat_level;

                    break;
                }
            }


            

                MessageBox.Show("Hero updated successfully.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);

                FileStream fs = new FileStream(File_Name, FileMode.Create, FileAccess.Write);
                StreamWriter sw = new StreamWriter(fs);

                foreach (Hero hero in Add_Hero.Heroes)
                {
                    sw.WriteLine($"{hero.ID}%{hero.Name}%{hero.Age}%{hero.Superpower}%{hero.Hero_Exam_Score}%{hero.Rank}%{hero.Threat_Level}");
                }

                
                

            sw.Close();
                fs.Close();

            // Refresh DataTable in Form1
           

            // Close with OK so caller (Form1) can refresh UI or save file as needed
            this.DialogResult = DialogResult.OK;
                this.Close();
            
            
        }
    }
}
