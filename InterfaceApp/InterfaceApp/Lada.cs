using System;
using System.Collections.Generic;
using System.Text;

namespace InterfaceApp
{
    public class Lada:Transport, IGasoline 
    {
        public Lada(string model) : base(model) { }

        public override void Move()
        {
            Console.WriteLine($"Lada {Model} едет");
        }

        public void Refuel()
        {
            Console.WriteLine($"Lada {Model} заправлена");;
        }
    }
}
