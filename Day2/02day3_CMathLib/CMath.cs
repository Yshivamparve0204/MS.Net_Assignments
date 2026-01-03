using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _02day3_CMathLib
{
    public class CMath
    {
        public void Add(int a,int b)
        {
            Console.WriteLine($"add={a + b}");
        }
        private void Sub(int a,int b)
        {
            Console.WriteLine($"sub={a - b}");
        }
        protected void multi(int a,int b)
        {
            Console.WriteLine($"multi={a * b}");
        }
        internal void div(int a,int b)
        {
            Console.WriteLine($"div={a / b}");
        }
        protected internal void square(int a)
        {
            Console.WriteLine($"square={a * a}");
        }
    }
    public class AdvMath:CMath
    {
        public void Adv_WrapperMethod()
        {
            base.multi(5, 5);
            base.div(6, 3);
            base.square(5);
            base.Add(10, 20);
        }
    }
}
