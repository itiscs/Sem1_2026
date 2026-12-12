using System;
using System.Collections.Generic;
using System.Text;

namespace InterfaceApp
{
    public abstract class Transport  // расширяем
    {
        public string Model { get; private set; }

        public Transport(string model)
        {
            Model = model;
        }

        public abstract void Move();
    }
}
