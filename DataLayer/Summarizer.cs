using PRG_282_Project_.PresentationLayer;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PRG_282_Project_.DataLayer
{
    public class Summarizer
    {
        public Summarizer() { }

        public string Summarize(List<Hero> data)
        {
            int tothero = 0, totage = 0, totscore = 0, totS = 0, totA = 0, totB = 0, totC = 0;
            double avgage = 0, avgscore = 0;

            if (data.Count == 0)
            {
                MessageBox.Show("No data to summarize.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return "No data to summarize.";
            }

            //Goes through each entry in the Heroes list and adds its data to the totals
            foreach (Hero hero in data)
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

            //Then calculates necessary averages
            avgage = totage / tothero;
            avgscore = totscore / tothero;

            //Creates a report string to be returned to main program
            string report = $"Average age: \t{avgage}\nAverage score:\t{avgscore}\n\nTotal heroes:\t{tothero}\n\nTotal S:\t\t{totS}\nTotal A:\t\t{totA}\nTotal B:\t\t{totB}\nTotal C:\t\t{totC}";

            //Saving prompt
            bool save = MessageBox.Show($"{report}\n\nDo you want to save this report to file?", "Report", MessageBoxButtons.YesNo, MessageBoxIcon.Information).ToString() == "Yes";

            //If "yes" is clicked on above prompt, otherwise continues
            if (save)
            {
                try
                {
                    SaveSummary(report);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

            //Returns report string
            return report;
        }

        void SaveSummary(string report)
        {
            FileStream fs = new FileStream("summary.txt", FileMode.Append, FileAccess.Write);
            StreamWriter sw = new StreamWriter(fs);

            sw.WriteLine($"Report generated on {DateTime.Now}:\n" + report + "\n\n");

            sw.Close();
            fs.Close();

            MessageBox.Show("Report saved successfully.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
