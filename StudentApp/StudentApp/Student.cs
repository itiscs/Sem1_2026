using System;
using System.Collections.Generic;
using System.Text;

namespace StudentApp
{
    public class Student:Person
    {
        public string Group { get; set; }

        //public Student()
        //{
        //}
        public Student(string name, int age, string group, decimal bal):
                      base(name,age,bal)
        {
            Group = group;
        }

        public override void PrintInfo()
        {
            Console.WriteLine($"Student: {Name} {Age} {Group} {_balance}$");
        }
        public override string ToString()
        {
            return $"tostring student {Name}";
        }
    }
}
