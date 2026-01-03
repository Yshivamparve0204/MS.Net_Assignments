using System.Runtime.Serialization.Formatters.Binary;

namespace day5_binary_serialization
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string filePath = @"C:\Users\IET\Desktop\MS .Net\Day2\day5_binary_serialization\Files\Employee Data.txt";
            Emp e = new Emp();
            e.EmpId = 101;
            e.EmpName = "abc";
            e.EmpAddress = "pune";


            Emp e1 = new Emp();
            e1.EmpId = 102;
            e1.EmpName = "shivam";
            e1.EmpAddress = "junnar";

            Emp[] emps = new Emp[3];
            emps[0] = e;
            emps[1] = e1;

            // binary serialization


            FileStream fs = null;
            if (File.Exists(filePath))
            {
                fs = new FileStream(filePath, FileMode.Append, FileAccess.Write);
            }
            else
            {
                fs = new FileStream(filePath, FileMode.OpenOrCreate, FileAccess.Write);
            }
            BinaryFormatter bf = new BinaryFormatter();
           
            
                bf.Serialize(fs, emps);
         
         
            fs.Close();
            Console.Write("done");


            // binary deserialization 


            //FileStream fs = null;
            //if (File.Exists(filePath))
            //{
            //    fs = new FileStream(filePath, FileMode.Open, FileAccess.Read);
            //}
            //else
            //{
            //    Console.WriteLine(" file not exists");
            //}

            //BinaryFormatter bf = new BinaryFormatter();
            //Emp empdata = bf.Deserialize(fs) as Emp;
            //fs.Close();

            //Console.WriteLine($"Id : {e.EmpId}, Name: {e.EmpName}, Address: {e.EmpAddress}");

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
}
