using System.Collections.Specialized;


namespace day4_Oberver_Pattern
{
    public delegate void notifyEventHandler(string msg);
    internal class Program
    {
        static void Main(string[] args)
        {
            Publisher publisher = new Publisher();
            Subscriber subscriber = new Subscriber();

            publisher.Notify += subscriber.methodA;
            publisher.Notify += subscriber.methodB;


            publisher.notifySubscribers("The Grand Sale is UP! Upto 70% off on selected products!");

            publisher.Notify -= subscriber.methodB;

            publisher.notifySubscribers("Flash Sale! Extra 10% off on Electronics!");
                

        }
    }

   public class Subscriber
    {
        public void methodA(string msg)
        {
            Console.WriteLine($"MethodA recieved: {msg} via sms");
        }
        public void methodB(string msg)
        {
            Console.WriteLine($" methodB recieved: {msg} via sms");
        }
    }

    public class Publisher
    {
        public event notifyEventHandler Notify;

        public void notifySubscribers(string message)
        {
            Notify?.Invoke(message);
        }
    }
}
