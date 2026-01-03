using System.Reflection.Metadata.Ecma335;
using System.Runtime.CompilerServices;

namespace _04day2_Demo_Sealedclass
{
    internal class Program
    {
        static void Main(string[] args)
        {
            MyMath m = new MyMath();
            m.sayHello();
            m.square(10);

        }
    }

    public sealed class Cmath
    {
        public int add(int x,int y)
        { 
            return x+y;
        }

        public int sub(int x,int y)
        {
            return x - y;
        }
    }

    public class AdvanceMath
    {
        public virtual int square(int x)
        {
            return x * x;
        }
    }

    public class MyMath : AdvanceMath
    {
        public sealed override int square(int x)
        {
            return x * x * 100;
        }
        public virtual void sayHello()
        {
            Console.WriteLine("hello");
        }
    }

    public class MyMath2 :MyMath
    {
        //private override int square(int x)
        //{
        //    return x * x * 1000;
        //}

        public override void sayHello()
        {
            Console.WriteLine("hello from shivam");
        }
    }
}
