using _02day3_CMathLib;
using System.Security.Cryptography.X509Certificates;
namespace _03day3_TestCMath

{
    internal class Program
    {
        static void Main(string[] args)
        {
            CMath cmath = new CMath();
            cmath.Add(10, 120);

            AdvMath adv = new AdvMath();
            adv.Adv_WrapperMethod();

            MyMath mymath = new MyMath();
            mymath.wrappermethod();
            mymath.mult(10, 34);


        }
    }

   public class MyMath :CMath
    {
        public void wrappermethod()
        {
            base.multi(10, 20);
            base.square(10);
            base.Add(10, 20);
        }
            public void mult(int x,int y)
            {
                Console.WriteLine(x * y);
            }
  
        
    }
}
