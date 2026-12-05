using System;
using System.Collections.Generic;
using System.Text;

namespace EquationApp
{
    public class Equation0:Equation   // c = 0
    {
        protected double _c;
        public Equation0(double c)
        {
            _c = c;
        }

        public override void Solve()
        {
            if (_c == 0)
            {
                _countRes = int.MaxValue;
            }
            else 
            {
                _countRes = 0;
            }
        }

        public override void PrintSolution()
        {
            if (_countRes == 0)
                Console.WriteLine("Ответов нет!");
            else
                Console.WriteLine("Вся числовая ось!");
        }

        public override string ToString()
        {
            return $"{_c} = 0";
        }

    }
}
