using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Text;

namespace EquationApp
{
    internal class Equation2 : Equation1 // ax^2+bx+c=0
    {
        protected double _a;
        protected double x2;

        public Equation2(double a, double b, double c) : base(b,c)
        {
            _a = a;
        }

        public override void Solve()
        {
            if (_a == 0)
                base.Solve();
            else
            {
                var discr = _b * _b - 4 * _a * _c;
                if (discr < 0)
                    _countRes = 0;
                else
                {
                    _countRes = 2;
                    x1 = (-_b + Math.Sqrt(discr)) / (2 * _a);
                    x2 = (-_b - Math.Sqrt(discr)) / (2 * _a);
                }
            }
        }

        public override void PrintSolution()
        {
            if (_countRes == 2)
                Console.WriteLine($" x1 = {x1:F2}  x2 = {x2:F2} ");
            else if(_countRes == 0)
                Console.WriteLine($"вещественнных корней нет");
            else
                base.PrintSolution();
        }

        public override string ToString()
        {
            string str = $"{_a}x^2";

            if (_b < 0)
                str += $" - {Math.Abs(_b):F2}x";
            else 
                str += $" + {_b:F2}x";

            if (_c < 0)
                str += $" - {Math.Abs(_c):F2} = 0";
            else
                str += $" + {_c:F2} = 0";

            return str;
        }

    }
}
