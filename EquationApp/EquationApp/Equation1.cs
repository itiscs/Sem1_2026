using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace EquationApp
{
    public class Equation1 : Equation0  // bx+c=0
    {
        protected double _b;
        protected double x1;

        public Equation1(double b, double c):base(c)
        {
            _b = b;
        }

        public override void Solve()
        {

            if (_b == 0)
                base.Solve();
            else
            {
                x1 = -_c / _b;
                _countRes = 1;
            }
        }

        public override void PrintSolution()
        {
            if (_countRes == 1)
                Console.WriteLine($" x = {x1:F2}");
            else
                base.PrintSolution();
        }

        public override string ToString()
        {
            if(_c < 0)
                return $"{_b:F2}x -  {Math.Abs(_c):F2} = 0";

            return $"{_b:F2}x + {_c:F2} = 0";
        }


    }
}
