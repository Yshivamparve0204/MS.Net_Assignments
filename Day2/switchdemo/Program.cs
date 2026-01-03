namespace switchdemo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("enter day in number");
            string choice= Console.ReadLine();
            int day =Convert.ToInt32(choice);
          
            switch (day)
            {
                case 0:
                    Console.WriteLine("Sunday");
                    break;
                case 1:
                    Console.WriteLine("Monday");
                    break;
                case 2:
                    Console.WriteLine("Tuesday");
                    break;
                case 3:
                    Console.WriteLine("Wednesday");
                    break;
                case 4:
                    Console.WriteLine("Thursday");
                    break;
                case 5:
                    Console.WriteLine("friday");
                    break;
                case 6:
                    Console.WriteLine("Saturday");
                    break;
                default:
                    Console.WriteLine("invalid choice!!");
                    break;
            }
        }
    }
}
