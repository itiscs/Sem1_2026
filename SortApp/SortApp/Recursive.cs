using System;
using System.Collections.Generic;
using System.Text;

namespace SortApp
{
    internal class Recursive
    {

        public long Fact(int i)
        {
            if(i == 0) 
                return 1;

            return i * Fact(i - 1);
        }

        public long Fibonacсi(int k)
        {
            if (k == 1 || k == 2)
                return 1;

            return Fibonacсi(k - 1) + Fibonacсi(k - 2);
        }


    }
}
