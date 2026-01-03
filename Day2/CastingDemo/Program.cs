namespace CastingDemo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int x = 100;
            string str = "hello";
            Object obj1 = new Object();
            obj1 = x;
            Console.WriteLine(obj1);
            str = Convert.ToString(x);//boxing
            string str2 = x.ToString();//boxing

            int y = Convert.ToInt32(obj1); //unboxing

            Console.WriteLine("str: {0}, str2: {1}, y:{2}", str, str2, y);
        }
    }
}
