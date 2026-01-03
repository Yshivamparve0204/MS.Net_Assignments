using System.Transactions;

namespace _03day2_Demo_Singleton
{
    internal class Program
    {
        static void Main(string[] args)
        {
            while(true)
            {
                Console.WriteLine("enter yout db choice  1. sqlserver 2. Mysql server  3. oracle server");
                int dbchoice = Convert.ToInt32(Console.ReadLine());
                DatabaseFactory factory = new DatabaseFactory();
                Database someDatabaseObject = factory.getDatabaseName(dbchoice);
                Console.WriteLine("enter db operation type 1. insert 2. update  3. delete");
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
                        Console.WriteLine("invalid choice");
                        break;

                }
                Console.WriteLine("Do you want to continue 'y/n' ");
                string ynchoice = Console.ReadLine();
                if(ynchoice == "n")
                {
                    break;
                }

            }
        }
    }

    public abstract class Database
    {
        public Logger _logger = null;

        public Database()
        {
            _logger = Logger.GetLogger();
        }
        protected abstract void doInsert();
        protected abstract void doUpdate();
        protected abstract void doDelete();
        protected abstract string getDatabaseName();

        public void insert()
        {
            doInsert();
            _logger.Log($" inserted from {getDatabaseName()} done");
        }
        public void update()
        {
            doUpdate();
            _logger.Log($" updated from {getDatabaseName()} done.");
        }
        public void delete()
        {
            doDelete();
            _logger.Log($" deleted from {getDatabaseName()} done.");
        }
    }

    public class DatabaseFactory
    {
        internal Database getDatabaseName(int dbchoice)
        {
            Database db = null;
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

    public class MySqlServer : Database
    {
        protected override void doDelete()
        {
            Console.WriteLine("record deleted in MySQL successfully");
        }

        protected override void doInsert()
        {
            Console.WriteLine("record inserted in MySQL successfully");
        }

        protected override void doUpdate()
        {
            Console.WriteLine("record updated in MySQL successfully");
        }

        protected override string getDatabaseName()
        {
            return "MySQL Server";
        }
    }

    public class SqlServer : Database
    {
        protected override void doDelete()
        {
            Console.WriteLine("record deleted in sql successfully");
        }

        protected override void doInsert()
        {
            Console.WriteLine("record inserted in sql successfully");
        }

        protected override void doUpdate()
        {
            Console.WriteLine("record updated in sql successfully");
        }

        protected override string getDatabaseName()
        {
            return "SQL Server";
        }
    }

    public class OracleServer: Database
    {
        protected override void doDelete()
        {
            Console.WriteLine("record deleted in oracle successfully");
        }

        protected override void doInsert()
        {
            Console.WriteLine("record inserted in oracle successfully");
        }

        protected override void doUpdate()
        {
            Console.WriteLine("record updated in oracle successfully");
        }

        protected override string getDatabaseName()
        {
            return "Oracle Server";
        }
    }

    public class Logger
    {
        private static readonly Logger _logger1 = new Logger();
        private Logger()
        {
            Console.WriteLine("logger object is created for the first time");
        }
        public static Logger GetLogger()
        {
            return _logger1;
        }
        public void Log(string message)
        {
            Console.WriteLine("---logged at {0}, message : {1}", DateTime.Now.ToString(), message);
        }

    }
}
