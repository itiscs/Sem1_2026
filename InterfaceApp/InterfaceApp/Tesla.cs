using System;
using System.Collections.Generic;
using System.Text;

namespace InterfaceApp
{
    public class Tesla : Transport, IElectric
    {
        public Tesla(string model) : base(model)
        {
        }

        public override void Move()
        {
            Console.WriteLine($"Tesla {Model} едет"); ;
        }

        public void Recharge()
        {
            Console.WriteLine($"Tesla {Model} заряжена"); ;
        }
    }
}
