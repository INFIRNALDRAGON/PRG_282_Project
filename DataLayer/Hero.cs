using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PRG_282_Project_.DataLayer
{
    public class Hero
    {
        public int ID { get; set; }
        public string Name { get; set; }

        public int Age { get; set; }
        public string Superpower { get; set; }
        public int Hero_Exam_Score { get; set; }

        public char Rank;

        public string Threat_Level;

        public Hero()
        { }

        public Hero(int iD, string name, int age, string superpower, int hero_Exam_Score, char rank, string threat_Level)
        {
            ID = iD;
            Name = name;
            Age = age;
            Superpower = superpower;
            Hero_Exam_Score = hero_Exam_Score;
            Rank = rank;
            Threat_Level = threat_Level;
        }



    }
}
