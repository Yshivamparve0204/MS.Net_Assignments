namespace _01day2_Opps_Interface
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("enter your db Choice 1. SqlServer 2. MySqlServer  3. OracleServer");
            int dbchoice = Convert.ToInt32(Console.ReadLine());

            DataBaseFactory factory = new DataBaseFactory();
            IDatabase someDatabaseObject = factory.getSomeDatabase(dbchoice);
            Console.WriteLine("enter db operation choice : 1. insert 2. update  3. delete");
            int opchoice = Convert.ToInt32(Console.ReadLine());
            switch (opchoice)
            {
                case 1:
                    someDatabaseObject.insert();
                    break;
                case 2:
                    someDatabaseObject.update();
                    break;
                case 3:
                    someDatabaseObject.delete();
                    break;
                default:
                    Console.WriteLine("Invalid db operation choice");
                    break;

            }

        }
    }

    public interface IDatabase
    {
        void insert();
        void update();
        void delete();
    }

    public class DataBaseFactory
    {
        public IDatabase  getSomeDatabase(int dbchoice)
        {
            IDatabase db = null;
            switch (dbchoice)
            {
                case 1:
                    db = new SqlServer();
                    break;
                case 2:
                    db = new MySqlServer();
                    break;
                case 3:
                    db = new OracleServer();
                    break;
                default:
                    db = null;
                    break;
            }
            return db;
        }
    }
    public class MySqlServer : IDatabase
    {
        public void delete()
        {
            Console.WriteLine("delete method");
        }

        public void insert()
        {
            Console.WriteLine("insert method");
        }

        public void update()
        {
            Console.WriteLine("update method");
        }
    }

    public class OracleServer : IDatabase
    {
        public void delete()
        {
            Console.WriteLine("delete method");
        }

        public void insert()
        {
            Console.WriteLine("insert method");
        }

        public void update()
        {

            Console.WriteLine("update method");
        }
    }
    public class SqlServer : IDatabase
    {
        public void delete()
        {
            Console.WriteLine("delete method");
        }

        public void insert()
        {
            Console.WriteLine("insert method");
        }

        public void update()
        {

            Console.WriteLine("update method");
        }
    }
}



