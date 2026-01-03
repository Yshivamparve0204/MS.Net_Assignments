using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InterfaceDemo1
{
    internal interface Inter1
    {
        int add(int x,int y);
        int sub(int x, int y);
        void Message();
    }

    public interface Inter2
    {
        int add(int x, int y);
        int mult(int x, int y);
    }

    public interface Idemo
    {
        void doget(string msg);
    }
    
    // implicit implementati
    public class MyClass1 : Inter1, Inter2
    {
        public int add(int x, int y)
        {
            return x + y;
        }

        public int mult(int x, int y)
        {
            return x * y;
        }

        public int sub(int x, int y)
        {
            return x - y;
        }
    }
    //implemnt interface explicitely
    public class Myclass : Inter1, Inter2
    {
        int Inter1.add(int x, int y)
        {
            return x+y;
        }

        int Inter2.add(int x, int y)
        {
            return (x + y) * 100;
        }

        int Inter2.mult(int x, int y)
        {
            return x * y; 
        }

        int Inter1.sub(int x, int y)
        {
            return x - y;
        }
        public void Inter1.Message()
        {
            Console.WriteLine("this is myclass method");
        }

        public class MyClass3 : Idemo
        {
            public void doget(string msg)
            {
             Console.WriteLine(msg);
            }


        }
    }
}
