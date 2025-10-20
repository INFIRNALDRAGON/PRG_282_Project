using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using PRG_282_Project_.DataLayer;
using PRG_282_Project_.PresentationLayer;

namespace PRG_282_Project_.BuisnessLayer
{
    internal class Delete
    {
        string File_Name = "HeroData.txt";
        public Delete() { }

        public Delete(Hero hero) 
        { 
            bool Conformation = MessageBox.Show("Are you sure you want to delete " + hero.Name + " from the database?", "Delete Hero", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes;

            if (Conformation)
            {
                foreach (Hero h in Add_Hero.Heroes)
                {
                    if (h.ID == hero.ID)
                    {
                        Add_Hero.Heroes.Remove(h);
                        break;
                    }
                }

                FileStream fs = new FileStream(File_Name, FileMode.Create, FileAccess.Write);
                StreamWriter sw = new StreamWriter(fs);

                foreach (Hero h in Add_Hero.Heroes)
                {
                    sw.WriteLine($"{h.ID}%{h.Name}%{h.Age}%{h.Superpower}%{h.Hero_Exam_Score}%{h.Rank}%{h.Threat_Level}");
                }

                sw.Close();
                fs.Close();

                MessageBox.Show(hero.Name + " has been deleted from the database.", "Hero Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                

            }
            else
            {
                MessageBox.Show("Deletion cancelled.", "Cancel", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}
