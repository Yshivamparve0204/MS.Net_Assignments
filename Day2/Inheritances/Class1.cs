using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inheritances
{
    internal class Class1
    {
        public static void Main(String[]args)
        {
            A obj1 = new A();
            obj1.add(20,30);
            Base obj = new Base();
            obj.Sub(20, 10);
            obj.add(20, 10);
            int c=obj.multi(10, 20);
            Console.WriteLine(c);
        }
    }
}
