using System.Data.SqlTypes;

namespace FactoryPatternDemo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("enter your choice 1)mysql server,2)oracle server,3)sql");
            int ch =Convert.ToInt32( Console.ReadLine());
            DataBaseFactory factory = new DataBaseFactory();
            Database t = factory.GetSomeDataBase(ch);
            Console.WriteLine("enter your choice for db operation 1)insert,2)update,3)delete");
            int ch1 = Convert.ToInt32(Console.ReadLine());
            switch(ch1)
            {
                case 1:
                    t.insert();
                    break;
                case 2:
                    t.update();
                    break;
                case 3:
                    t.delete();
                    break;
                default:
                    Console.WriteLine("wrong choice");
                    break;
            }
            switch (ch)
            {
                case 1:

                    break;
            }
        }
        public interface Database
        {
            public void insert();
            public void update();
            public void delete();
        }
        public class DataBaseFactory
        {
            public Database GetSomeDataBase(int ch)
            {
                Database db = null;
                switch(ch)
                {
                    case 1:
                        db = new mysql();
                        break;
                    case 2:
                        db = new oracle();
                        break;
                    case 3:
                        db = new sql();
                        break;
                    default:
                        db = null;
                        break;
                }
                return db;
            }
            public class mysql : Database
            {
                public void delete()
                {
                    Console.WriteLine("deleted successfully in mysql server");
                }

                public void insert()
                {
                    Console.WriteLine("insert successfully in mysql server");
                }

                public void update()
                {
                    Console.WriteLine("updated successfully in mysql server");
                }
            }
            public class oracle : Database
            {
                public void delete()
                {
                    Console.WriteLine("deleted successfully in oracle server");
                }

                public void insert()
                {
                    Console.WriteLine("insert successfully in oracle server");
                }

                public void update()
                {
                    Console.WriteLine("update successfully in oracle server");
                }
            }
            public class sql : Database
            {
                public void delete()
                {
                    Console.WriteLine("deleted successfully in sql server");
                }

                public void insert()
                {
                    Console.WriteLine("insert successfully in sql server");
                }

                public void update()
                {
                    Console.WriteLine("update successfully in sql server");
                }
            }
        }
    }
}
