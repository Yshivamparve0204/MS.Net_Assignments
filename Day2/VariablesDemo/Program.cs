namespace VariablesDemo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int x = 42;
            System.Int32 y = 234;
            double d = 3.142;
            Console.WriteLine("x= {0}, y= {1}, d= {2}", x, y, d);

            string str = "shivam";
            string[] str2 = new string[10];
            str2[0] = "parve";
            str2[1] = "shiv";

            foreach (var item in str2)
            {
                Console.Write(item + ", ");
            }

            Console.WriteLine(str);
            Console.WriteLine(str2);

            string str3 = new string("shivam parve");
            Console.WriteLine(str3);

            char[] charr = new char[10];
            charr[0] = 'A';
            charr[1] = 'B';
            Console.WriteLine(charr);
        }
    }
}