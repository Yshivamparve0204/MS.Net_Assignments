using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InterfaceDemo
{
    internal interface Color
    {
        public void getColor();
    }
    
   class Blue : Color
    {
        public void getColor()
        {
            Console.WriteLine("this is blue color");
        }
    }

    class Pink : Color
    {
        public void getColor()
        {
            Console.WriteLine("this is pink color");
        }
    }
   
}
