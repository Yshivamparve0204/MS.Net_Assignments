using System.Security.Cryptography.X509Certificates;
using static InterfaceDemo1.Myclass;

namespace InterfaceDemo1
{
    internal class Program 
    {
        static void Main(string[] args)
        {
            Console.WriteLine("enter your choice 1. inter1  2. inter2");
            int ch = Convert.ToInt32(Console.ReadLine());
            switch (ch)
            {
                case 1:
                    Inter1 obj1 = new Myclass();
                    Console.WriteLine(obj1.add(20, 10));
                    Console.WriteLine(obj1.sub(20, 10));
                    //Myclass m = new Myclass();
                    obj1.Message();
                    
                    break;

                case 2:
                    Inter2 obj2 = new Myclass();
                    Console.WriteLine(obj2.add(30, 15));
                    Console.WriteLine(obj2.mult(30, 15));
                    break;

                default:
                    Console.WriteLine("invalid choice");
                    break;

            }

            MyClass3 obj = new MyClass3();
            obj.doget("shivam Parve");


        }
    }
}
