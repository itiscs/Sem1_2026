using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace StudentApp
{
    public class Teacher:Person
    {
        public string Subject { get; set; }

        //public Teacher()        
        //{
        //}
        public Teacher(string name, int age, string subj, decimal bal)
             :base(name,age,bal)
        {
            Subject = subj;
        }
        public override void PrintInfo()
        {            
            Console.WriteLine($"Teacher: {Name} {Age} {Subject} {_balance}$");
        }
        public override string ToString()
        {
            return $"tostring teacher {Name}";
        }
    }
}
