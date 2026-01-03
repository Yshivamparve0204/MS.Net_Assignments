using System.Security.Cryptography.X509Certificates;

namespace _05day3_Delegates
{
    public delegate void hiidelegate();
    public delegate void saydelegate(string str);
    public delegate int addDelegate(int x, int y);
    public delegate int subDelegate(int a, int b);
    public delegate int squaredelegate(int n);

    internal class Program
    {
        static void Main(string[] args)
        {
            // first way to call 
            //sayHii();


            //MyClass myclass= new MyClass();
            //myclass.add(10, 20);
            //myclass.sub(10, 20);


            // third way to call 
            hiidelegate hdel = new hiidelegate(Program.sayHii);
            saydelegate sdel = new saydelegate(Program.saySomething);
            hdel.Invoke();
            sdel.Invoke("shivam");
            MyClass myclass = new MyClass();
            addDelegate adddel = new addDelegate(myclass.add);
            subDelegate subdel = new subDelegate(myclass.sub);
                
           int n = adddel(100, 200);
            int n1 =subdel.Invoke(200, 49);
            Console.WriteLine($"add: {n}, sub: {n1}");

            Console.WriteLine("enter number to calculate square");
            int num = Convert.ToInt32(Console.ReadLine());

            MyClass1 myclass1 = new MyClass1();
            squaredelegate sqrdel = new squaredelegate(myclass1.square);
            Console.WriteLine(sqrdel(num));

        
             
        }
            static void sayHii()
            {
                Console.WriteLine("hii");
            }

            static void saySomething(string name)
            {
             Console.WriteLine($"Something: {name}");
            }
        }

    public class MyClass
    {
        public int add(int x, int y)
        {
            return x + y;
        }
        public int sub(int x, int y)
        {
            return x - y;
        }
    }

    public class MyClass1
    {
    public int square(int x)
        {
            return x * x;
        }
    }
}
