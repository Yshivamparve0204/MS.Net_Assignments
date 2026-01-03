namespace _01day3_Properties
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Employee e = new Employee();
            e.eid = 1;
            int id = e.eid;
            Console.WriteLine($"Id={id}");
            e.name = "abc";
            string n = e.name;
            Console.WriteLine($"name={n}");
            e.address = "pqr";
            string adr = e.address;
            Console.WriteLine($"address={adr}");
        }
    }
    class Employee
    {
        private int _eid;
        private string _ename;
        private string _address;

        public int eid
        {
            set
            {
                _eid = value;
            }
            get
            {
                return _eid;
            }
        }

        public string name
        {
            set
            {
                if(value!=null)
                {
                    _ename ="mr/mrs."+ value;
                }
                else
                {
                    _ename = "not valid";
                }
                
            }
            get
            {
                return _ename;
            }
        }
        public string address
        {
            set
            {
                _address = value;
            }
            get
            {
                return _address;
            }
        }
    }
}
