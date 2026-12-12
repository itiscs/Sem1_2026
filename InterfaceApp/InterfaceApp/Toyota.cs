using System;
using System.Collections.Generic;
using System.Text;

namespace InterfaceApp
{
    public class Toyota : Transport, IElectric, IGasoline
    {
        public Toyota() : base("Prius")
        {
        }

        public override void Move()
        {
            Console.WriteLine($"Toyota {Model} едет"); ;
        }

        public void Recharge()
        {
            Console.WriteLine($"Toyota {Model} заряжена"); ;
        }

        public void Refuel()
        {
            Console.WriteLine($"Toyota {Model} заправлена"); ;
        }
    }
}
