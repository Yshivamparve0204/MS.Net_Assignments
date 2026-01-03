using System.Security.Cryptography.X509Certificates;

namespace day4_CollectionDemo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //int[] arr = new int[5];
            //arr[0] = 1;
            //arr[1] = 2;
            //arr[2] = 3;
            //arr[3] = 4;
            //arr[4] = 5;

            //for (int i = 0; i < arr.Length; i++)
            //{
            //    Console.WriteLine(arr[i]);
            //}



            //string[] names = new string[3];
            //names[0] = "shivam";
            //names[1] = "parve";

            //for (int i = 0; i < names.Length; i++)
            //{
            //    Console.WriteLine(names[i]);
            //}


            Emp e1 = new Emp();
            e1.Eid = 1;
            e1.Ename = "shiv";
            e1.Address = "pune";

            Emp e2 = new Emp();
            e1.Eid = 2;
            e1.Ename = "shivam";
            e1.Address = "junnar";

            Emp e3 = new Emp();
            e1.Eid = 3;
            e1.Ename = "kunal";
            e1.Address = "shivaji nagar";

            Book book = new Book();
            book.Author = "pritam";
            book.BookName = "history";


            //Emp[] emps = new Emp[3];
            //emps[0] = e1;
            //emps[1] = e2;
            //emps[2] = e3;

            
            //for (int i = 0; i < emps.Length; i++)
            //{

            //    Console.WriteLine($"Id:{emps[i].Eid}, Name:  {emps[i].Ename}, Address: {emps[i].Address} ");
            //}

            //Object
            Object[] obj = new object[4];
            obj[0] = 12;
            obj[1] = e1;
            obj[2] = book;
            obj[3] = "something";
            //for(int i=0;i<obj.Length;i++)
            //{
            //    Console.WriteLine(obj[i]);
            //}

            #region conversion old type
            for (int i = 0; i < obj.Length; i++)
            {
                object element = obj[i];
                Type type = element.GetType();
                if (type.ToString() == "System.Int32")
                {
                    int j = Convert.ToInt32(element);
                    Console.WriteLine($"value={j},Type={type.ToString()}");
                }
                if (type.ToString() == "day4_CollectionDemo.Emp")
                {
                    Emp e = (Emp)element;
                    Console.WriteLine($"value={e.Eid},value={e.Ename},value={e.Address},Type={type.ToString()}");
                }
                if (type.ToString() == "day4_CollectionDemo.Book")
                {
                    Book b = (Book)element;
                    Console.WriteLine($"value={b.BookName},Type={type.ToString()}");
                }
                if (type.ToString() == "System.String")
                {
                    string str = Convert.ToString(element);
                    Console.WriteLine($"value={str},Type={type.ToString()}");
                }
            }
            #endregion

            #region type conversion new type
            for (int i = 0; i < obj.Length; i++)
            {
                Object element = obj[i];
                if (element is int)
                {
                    int j = Convert.ToInt32(element);
                    Console.WriteLine($"value={j},Type={element.GetType().ToString()}");

                }
                if (element is Emp)
                {
                    Emp e = element as Emp;
                    Console.WriteLine($"value={e.Eid} {e.Ename} {e.Address},Type={element.GetType().ToString()}");
                }
                if (element is Book)
                {
                    Book b = element as Book;
                    Console.WriteLine($"value={b.BookName} {b.Author},type={element.GetType().ToString()}");
                }
                if (element is String)
                {
                    string str = element as String;
                    Console.WriteLine($"value={str},type={element.GetType().ToString()}");
                }
            } 
            #endregion

        }
    }

    public class Emp
    {
        private int _Eid;
        private string _Name;
        private string _Address;
        
        public int Eid
        {
            set
            {
                _Eid = value;
            }
            get
            {
                return _Eid;
            }
        }
        public string Ename
        {
            set
            {
                _Name = value;
            }
            get
            {
                return _Name;
            }
        }
        public string Address
        {
            set
            {
                _Address = value;
            }
            get
            {
                return _Address;
            }
        }
    }

    public class Book
    {
        private string _author;
        private string _bookName;

        public string Author
        {
            get { return _bookName; }
            set { _bookName = value; }
        }


        public string BookName
        {
            get { return _author; }
            set { _author = value; }
        }

    }
}
