namespace FactoryPattern
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Factory factory = new Factory();
          
            Console.WriteLine("enter your choice: 1)Shape 2)Shape1");
            int ch = Convert.ToInt32(Console.ReadLine());
            Ishape ishape = factory.getData(ch);
            Console.WriteLine("enter the shape you want 1)circle 2)rectangle 3)square");
            int ch1 = Convert.ToInt32(Console.ReadLine());
            switch(ch1)
            {
                case 1:
                    ishape.circle();
                    break;
                case 2:
                    ishape.rectangle();
                    break;
                case 3:
                    ishape.square();
                    break;
                default:
                    Console.WriteLine("Not found");
                    break;
            }

        }
    }
    public interface Ishape
    {
        public void circle();
        void rectangle();
        void square();
    }
    public class Factory
    {
        public Ishape getData(int ch) {
         Ishape s;
        s=null;
        switch(ch)
            {
            case 1:
                    s =new Shape();
            break;
            case 2:
            s=new Shape1();
            break;
            }
            return s;
}


    }
    public class Shape : Ishape
    {
        public void circle()
        {
            Console.WriteLine("this is circle method");
        }

        public void rectangle()
        {
            Console.WriteLine("this is rectangle method");
        }

        public void square()
        {
            Console.WriteLine("this is square mathod");
        }
    }
    public class Shape1 : Ishape
    {
        public void circle()
        {
            Console.WriteLine("this is circle method");
        }

        public void rectangle()
        {
            Console.WriteLine("this is rectangle method");
        }

        public void square()
        {
            Console.WriteLine("this is square method");
        }
    }
    }
