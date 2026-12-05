using System;
using System.Collections.Generic;
using System.Text;

namespace EquationApp
{
    public abstract class Equation
    {
        public static int Rate = 10;
        protected int _countRes;

        public virtual void Solve()
        {
            Console.WriteLine("решаем уравнение");
        }

        public abstract void PrintSolution();

        public static Equation CreateEquation(params double[] coefs)
        {
            if(coefs.Length == 1)
            {
                return new Equation0(coefs[0]);
            }
            if (coefs.Length == 2)
            {
                return new Equation1(coefs[0],coefs[1]);
            }
            if (coefs.Length == 3)
            {
                return new Equation2(coefs[0],coefs[1], coefs[2]);
            }
            throw new ArgumentException("Неправильное количество параметров!");

        }

    }
}
