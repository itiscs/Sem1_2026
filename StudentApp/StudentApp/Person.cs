using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace StudentApp
{
    public class Person
    {
        protected decimal _balance;
        public string Name { get; set; }
        public int Age { get; set; }

        //public Person()
        //{
        //}
        public Person(string name, int age, decimal balance)
        {
            Name = name;
            Age = age;
            _balance = balance;
        }

        public void AddBalance(decimal k)
        {
            _balance += k;
        }
        public void MinusBalance(decimal k)
        {
            if (k > _balance)
                new ArgumentException("недостаточно");
            else 
                _balance -= k;
        }

        public void PrintPersonInfo()
        {
            Console.WriteLine($"Person: {Name} {Age} {_balance}$");
        }

        public virtual void PrintInfo()
        {
            Console.WriteLine($"Person: {Name} {Age} {_balance}$");
        }

        public override string ToString()
        {
            return $"tostring person {Name}";
        }



    }
}
