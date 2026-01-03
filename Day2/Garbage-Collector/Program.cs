namespace Garbage_Collector
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //MyClass obj = new MyClass();
            //obj.SayHi();
            //obj.Dispose();
            using (MyClass obj2 = new MyClass())
            {
                obj2.SayHi();
            }
            GC.Collect(2);
            Console.WriteLine(GC.MaxGeneration);
            //MyClass obj3 = new MyClass();
            //Console.WriteLine(GC.GetGeneration(obj3));
            //GC.WaitForPendingFinalizers();
        }
    }
    public class MyClass : IDisposable
    {
        public void Dispose() {
            Console.WriteLine("disposer method get call");
            GC.SuppressFinalize(this);
        }
        public void SayHi()
        {
            Console.WriteLine("hi");
        }
        ~MyClass()
        {
            Console.WriteLine("destructor method is call");
        }
    }
}
