using System.Text.Json;
using System.Text.Json.Nodes;
using System.Xml.Serialization;

namespace day5_demo_serialization
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string filepath = @"C:\Users\IET\Desktop\MS .Net\Day2\day5_demo_serialization\Files\data.xml";
            string filepath1 = @"C:\Users\IET\Desktop\MS .Net\Day2\day5_demo_serialization\Files\data1.json";

            Emp e1 = new Emp();
            e1.EmpId = 1;
            e1.EmpName = "shivam";
            e1.EmpAddress = "Pune";

            //Type type = e1.GetType();
            //XmlSerializer xr = new XmlSerializer(type);


            // xml serialization 


            //FileStream fs = null;
            //if (File.Exists(filepath))
            //{
            //    fs = new FileStream(filepath, FileMode.Append, FileAccess.Write);

            //}
            //else
            //{
            //    fs = new FileStream(filepath, FileMode.OpenOrCreate, FileAccess.Write);

            //}

            //XmlSerializer xr = new XmlSerializer(typeof(Emp));
            //xr.Serialize(fs, e1);
            //fs.Close();
            //Console.WriteLine("done");


            // xml desrialization 

            //FileStream fs = null;
            //if (File.Exists(filepath))
            //{
            //    fs = new FileStream(filepath, FileMode.Open, FileAccess.Read);

            //}
            //else
            //{
            //    Console.WriteLine("file not exists");

            //}

            //XmlSerializer xr = new XmlSerializer(typeof(Emp));
            //Emp em = xr.Deserialize(fs) as Emp;
            //fs.Close();

            //Console.WriteLine($"Id : {e1.EmpId}, Name: {e1.EmpName}, Address: {e1.EmpAddress}");


            // json serialization 


            //FileStream fs = null;
            //if (File.Exists(filepath1))
            //{
            //    fs = new FileStream(filepath1, FileMode.Append, FileAccess.Write);
            //}
            //else
            //{
            //    fs = new FileStream(filepath1, FileMode.OpenOrCreate, FileAccess.Write);
            //}

            //JsonSerializer.Serialize<Emp>(fs, e1);
            //fs.Close();
            //Console.WriteLine("done");


            // json deserialization

            FileStream fs = null;
            if (File.Exists(filepath1))
            {
                fs= new FileStream(filepath1, FileMode.Open,FileAccess.Read);
            }
            else
            {
                Console.WriteLine("file not found");
            }

           Emp empdata =  JsonSerializer.Deserialize<Emp>(fs);
            fs.Close();
            Console.WriteLine($"Id: {e1.EmpId}, Name: {e1.EmpName}, Address: {e1.EmpAddress}");

        }
    }

    [Serializable]
    public class Emp
    {
        private int _EmpId;
        private string _EmpName;


        private string _EmpAddress;

        public string EmpAddress
        {
            get { return _EmpAddress; }
            set { _EmpAddress = value; }
        }



        public string EmpName
        {
            get { return _EmpName; }
            set { _EmpName = value; }
        }

        public int EmpId
        {
            get { return _EmpId; }
            set { _EmpId = value; }
        }
    }
}