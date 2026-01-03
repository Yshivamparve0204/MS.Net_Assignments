using System.Runtime.Serialization.Formatters.Binary;

namespace day5_BinarySerialization
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string filePath = @"C:\Users\IET\Desktop\MS .Net\Day2\day5_BinarySerialization\File\Employee Data.txt";
            Emp e = new Emp();
            e.EmpId = 101;
            e.EmpName = "abc";
            e.EmpAddress = "pune";
            FileStream fs = null;
            if (File.Exists(filePath))
            {
                fs = new FileStream(filePath, FileMode.Append, FileAccess.Write);
            }
            else
            {
                fs = new FileStream(filePath, FileMode.OpenOrCreate, FileAccess.Write);
            }
           BinaryFormatter bf=new BinaryFormatter();
            bf.Serialize(fs, e);
            fs.Close();

           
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
