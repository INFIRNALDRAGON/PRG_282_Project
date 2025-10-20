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
using Microsoft.VisualBasic;// For InputBox
using PRG_282_Project_.BuisnessLayer;

namespace PRG_282_Project_
{
  
    public partial class Form1 : Form
    {
        public string File_Name = "HeroData.txt";
        public DataTable dt = new DataTable();

        public void UpdatedData(DataTable table)
        {
            dt = table;
            dataGridView1.DataSource = dt;
        }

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
        string currentfield = null;
        int freeid = 1;
        bool dataloaded = false;

        private void btn_Add_Hero_Click(object sender, EventArgs e)
        {
            if (!dataloaded)
            {
                MessageBox.Show("Please view heroes first.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }
            try
            {
                AddHeroInput();
            }
            catch (FormatException)
            {
                MessageBox.Show($"Invalid input in {currentfield} field.", "Format Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
        }

        private void AddHeroInput()
        {
            //ADD Hero Code

            //Capture data from mform into variables

            currentfield = "ID";
            int ID = int.Parse(tb_Id.Text); //Waiting for input from Regardt about lists and stuff. On hold until response is received
            foreach (Hero hero in Add_Hero.Heroes)
            {
                if (ID == hero.ID)
                {
                    throw new Exception($"ID of {ID} already exists in table.");
                }
            }

            currentfield = "Name";
            string Name = tb_Name.Text;
            if (Name.Length < 3)
            {
                throw new FormatException();
            }

            currentfield = "Age";
            int Age = int.Parse(tb_Age.Text);
            if (Age < 18)
            {
                throw new Exception("Hero not eligible for registration.");
            }

            currentfield = "Superpower";
            string Superpower = tb_Superpower.Text;
            if (Superpower.Length < 3)
            {
                throw new FormatException();
            }

            currentfield = "Hero Exam Score";
            int Exam_Score = int.Parse(tb_Exam_Score.Text);
            if (Exam_Score < 0 || Exam_Score > 100)
            {
                throw new FormatException();
            }


            Add_Hero Adder = new Add_Hero();

            Adder.HeroAdd(ID, Name, Age, Superpower, Exam_Score);
            MessageBox.Show("Hero added successfully", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);


            FileStream fs = new FileStream(File_Name, FileMode.Create, FileAccess.Write);
            StreamWriter sw = new StreamWriter(fs);

            foreach (Hero hero in Add_Hero.Heroes)
            {
                sw.WriteLine($"{hero.ID}%{hero.Name}%{hero.Age}%{hero.Superpower}%{hero.Hero_Exam_Score}%{hero.Rank}%{hero.Threat_Level}");

            }


            tb_Id.Clear();
            tb_Name.Clear();
            tb_Age.Clear();
            tb_Superpower.Clear();
            tb_Exam_Score.Clear();

            freeid++;

            sw.Close();
            fs.Close();
        }


        private void btn_view_heroes_Click(object sender, EventArgs e)
        {
            if (File.Exists(File_Name))
            {
                dt.Clear();
                Add_Hero.Heroes.Clear();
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
                        Hero hero = new Hero(int.Parse(values[0]), values[1], int.Parse(values[2]), values[3], int.Parse(values[4]), char.Parse(values[5]), values[6]);
                        Add_Hero.Heroes.Add(hero);
                        if (hero.ID == freeid)
                        {
                            freeid++;
                        }
                    }
                    sr.Close();

                }
                MessageBox.Show("Data loaded succesfully.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            dataloaded = true;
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

        private void btnNextAvailable_Click(object sender, EventArgs e)
        {
            if (!dataloaded)
            {
                MessageBox.Show("Please view heroes first.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
            else
            {
                tb_Id.Text = freeid.ToString();
            }
        }

        private void btnGenReport_Click(object sender, EventArgs e)
        {
            if (!dataloaded)
            {
                MessageBox.Show("Please view heroes first.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            int tothero = 0, totage = 0, totscore = 0, totS = 0, totA = 0, totB = 0, totC = 0;
            double avgage = 0, avgscore = 0;

            foreach (Hero hero in Add_Hero.Heroes)
            {
                tothero++;
                totage += hero.Age;
                totscore += hero.Hero_Exam_Score;
                switch (hero.Rank)
                {
                    case 'S':
                        totS++;
                        break;
                    case 'A':
                        totA++;
                        break;
                    case 'B':
                        totB++;
                        break;
                    case 'C':
                        totC++;
                        break;
                    default:
                        MessageBox.Show($"No rank for hero {hero.ID} in Heroes database. Click OK to crash.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        throw new Exception("Calculation error at summary switch case");
                }
            }

            avgage = totage / tothero;
            avgscore = totscore / tothero;

            string report = $"Average age: \t{avgage}\nAverage score:\t{avgscore}\n\nTotal heroes:\t{tothero}\n\nTotal S:\t\t{totS}\nTotal A:\t\t{totA}\nTotal B:\t\t{totB}\nTotal C:\t\t{totC}";

            bool save = MessageBox.Show($"{report}\n\nDo you want to save this report to file?", "Report", MessageBoxButtons.YesNo, MessageBoxIcon.Information).ToString() == "Yes";

            if (save)
            {
                FileStream fs = new FileStream("reports.txt", FileMode.Append, FileAccess.Write);
                StreamWriter sw = new StreamWriter(fs);

                sw.WriteLine($"Report generated on {DateTime.Now}:\n" + report + "\n\n");

                sw.Close();
                fs.Close();

                MessageBox.Show("Report saved successfully.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (!dataloaded)
            {
                MessageBox.Show("Please view heroes first.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            // Confirm update or prompt for ID
            bool Conformation = MessageBox.Show("Do you want to update the currently selected hero. If no is selected The Hero ID will be required", "Update Hero", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes;


            int ID = -1;

            if (Conformation)
            {

                foreach (DataGridViewRow row in dataGridView1.SelectedRows)
                {
                    ID = Convert.ToInt32(row.Cells["ID"].Value);
                }

            }
            else
            {
                // Prompt for ID
                string input = Interaction.InputBox("Enter hero ID:", "Update Hero", "1");

                // If user cancelled or submitted empty string, do nothing
                if (string.IsNullOrWhiteSpace(input))
                {
                    MessageBox.Show("Update cancelled.", "Cancel", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }


                // Parse safely
                if (!int.TryParse(input, out ID))
                {
                    MessageBox.Show("Invalid ID. Please enter a numeric value.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }




            if (ID == -1)
            {
                MessageBox.Show("Please select a hero to update in the data grid view.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            // Find the hero object
            Hero found = Add_Hero.Heroes.FirstOrDefault(h => h.ID == ID);
            if (found == null)
            {
                MessageBox.Show($"No hero with ID {ID} found.", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Open the Update form passing the actual Hero instance
            using (var updateForm = new PRG_282_Project_.BuisnessLayer.Update(found))
            {
                if (updateForm.ShowDialog(this) == DialogResult.OK)
                {
                    // Try to update the DataTable row bound to the grid
                    DataRow row = dt.Rows.Cast<DataRow>().FirstOrDefault(r => Convert.ToInt32(r["ID"]) == found.ID);
                    if (row != null)
                    {
                        row["Name"] = found.Name;
                        row["Age"] = found.Age.ToString();
                        row["Superpower"] = found.Superpower;
                        row["Exam Score"] = found.Hero_Exam_Score.ToString();
                        row["Rank"] = found.Rank;
                        row["Threat Level"] = found.Threat_Level;
                    }
                    else
                    {
                        // If the row isn't found for some reason, repopulate the DataTable from the list
                        dt.Clear();
                        foreach (var hero in Add_Hero.Heroes)
                        {
                            dt.Rows.Add(hero.ID, hero.Name, hero.Age.ToString(), hero.Superpower, hero.Hero_Exam_Score.ToString(), hero.Rank, hero.Threat_Level);
                        }
                    }

                    // Ensure grid redraws
                    dataGridView1.Refresh();
                }
            }
}

        private void btnDelete_Click(object sender, EventArgs e)
        {

            if (!dataloaded)
            {
                MessageBox.Show("Please view heroes first.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            // Confirm deletion or prompt for ID
            bool Conformation = MessageBox.Show("Do you want to delete the currently selected hero. If no is selected The Hero ID will be required", "Delete Hero", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes;


            int ID = -1;

            if (Conformation)
            {
                // Get ID from selected row
                foreach (DataGridViewRow row in dataGridView1.SelectedRows)
                {
                    ID = Convert.ToInt32(row.Cells["ID"].Value);
                }

            }
            else
            {

                // Prompt for ID
                string input = Interaction.InputBox("Enter hero ID:", "Delete Hero", "1");

                // If user cancelled or submitted empty string, do nothing
                if (string.IsNullOrWhiteSpace(input))
                {
                    MessageBox.Show("Deletion cancelled.", "Cancel", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                    

                // Parse safely
                if (!int.TryParse(input, out ID))
                {
                    MessageBox.Show("Invalid ID. Please enter a numeric value.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }



            // Validate ID
            if (ID == -1)
            {
                MessageBox.Show("Please select a hero to delete in the data grid view.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            Hero heroToRemove = Add_Hero.Heroes.FirstOrDefault(h => h.ID == ID);

            if (heroToRemove != null)
            {
                Delete deleter = new Delete(heroToRemove);
                // If deletion was confirmed and processed, remove from DataTable
                if (!Add_Hero.Heroes.Contains(heroToRemove))
                {
                    DataRow row = dt.Rows.Cast<DataRow>().FirstOrDefault(r => Convert.ToInt32(r["ID"]) == ID);
                    if (row != null)
                    {
                        dt.Rows.Remove(row);
                    }
                    dataGridView1.Refresh();
                }
            }
            else
            {
                MessageBox.Show($"No hero with ID {ID} found.", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

        }
    }
}

