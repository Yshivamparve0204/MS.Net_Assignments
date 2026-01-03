namespace FileIo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region StreamWriter
            string filePath = @"C:\Users\IET\Desktop\MS .Net\Day2\FileIo\File\FirstDemo.txt";
            //FileStream fs = null;
            //if (File.Exists(filePath))
            //{
            //    fs = new FileStream(filePath, FileMode.Append, FileAccess.Write);
            //}
            //else
            //{
            //    fs = new FileStream(filePath, FileMode.OpenOrCreate, FileAccess.Write);
            //}

            //StreamWriter writter = new StreamWriter(fs);
            //writter.WriteLine("hello welcome to file handling in .net");
            //writter.Flush();
            //writter.Close();
            //fs.Close();
            #endregion

            #region StreamReader
            //string filePath = @"C:\Users\IET\Desktop\MS .Net\Day2\FileIo\File\FirstDemo.txt";
            //FileStream fs = null;
            //if (File.Exists(filePath))
            //{
            //    fs = new FileStream(filePath, FileMode.Open, FileAccess.Read);
            //}
            //else
            //{
            //    Console.WriteLine("file does not exists");
            //}

            //StreamReader reader = new StreamReader(fs);
            //string content = reader.ReadToEnd();
            //reader.Close();
            //fs.Close();
            //Console.WriteLine(content); 
            #endregion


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
            StreamWriter writer = new StreamWriter(fs);
            writer.WriteLine(e);
            writer.Flush();
            writer.Close();
            fs.Close();

        }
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
