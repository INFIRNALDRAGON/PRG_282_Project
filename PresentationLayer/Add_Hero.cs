using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using PRG_282_Project_.DataLayer;


namespace PRG_282_Project_.PresentationLayer
{
    public class Add_Hero
    {
        // Create List Of Objects
        public static List<Hero> Heroes = new List<Hero> { };

        public int ID { get; set; }
        public string Name { get; set; }

        public int Age { get; set; }
        public string Superpower { get; set; }
        public int Hero_Exam_Score { get; set; }

        

        public Add_Hero()
        { }

        public void HeroAdd(int id, string name, int age, string superpower, int hero_exam_score)
        {
            ID = id;
            Name = name;
            Age = age;
            Superpower = superpower;
            Hero_Exam_Score = hero_exam_score;

            char rank;
            string threat_level;

            switch (Hero_Exam_Score)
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
                threat_level= "Error in Case Statement";
                    break;
            }






            Hero Hero = new Hero(ID, Name, Age, superpower, hero_exam_score,rank,threat_level);


            

            Heroes.Add(Hero);
        }
    }
}

        
