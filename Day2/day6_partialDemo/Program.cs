

using System.ComponentModel.Design;

namespace day6_partialDemo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region partial class
            //Demo obj = new Demo();

            //obj.mult(10, 20);
            //obj.add(10, 20); 
            #endregion

            #region null value defining 
            //string name = null;
            //int? deptId = null;
            //// int? deptId = 4545;
            //if (deptId.HasValue)
            //{
            //    Console.WriteLine($"deptId={deptId.Value}");
            //}
            //else
            //{
            //    Console.WriteLine($"deptId is null={deptId = null}");
            //} 
            #endregion


            #region alternative way to define null value
            //Nullable<int> dept = null;
            //Nullable<int> dept = 1234;
            //if (dept != null)
            //{
            //    if (dept.HasValue)
            //    {
            //        Console.WriteLine($"dept={dept.Value}");
            //    }
            //    else
            //    {
            //        Console.WriteLine("dept is null");
            //    }
            //}
            #endregion
            #region Object Initialization
            //Demo1 demo = new Demo1() { _id = 101 };
            //Demo1 demo1 = new Demo1() { _id = 101, _name = "abc" };
            //Demo1 demo2 = new Demo1() { _id = 101, _name = "abc", _description = "pune" };
            //Console.WriteLine($"id={demo._id}");
            //Console.WriteLine($"id={demo1._id},name={demo1._name}");
            //Console.WriteLine($"id={demo2._id},name={demo2._name},description={demo2._description}");

            #endregion
            #region Collection initialization
            //int[] arr = new int[4];
            //arr[0] = 10;
            //arr[1] = 20;
            //arr[2] = 30;
            //arr[3] = 40;
            //foreach(int a in arr)
            //{
            //    Console.WriteLine(a);
            //}
            //using collection initialization
            //int[] arr = new int[] { 1, 2, 3, 4, 5 };
            //foreach (int a in arr)
            //{
            //    Console.WriteLine(a);
            //}
            //string[] name = new string[] { "abc", "pqr", "xyz" };
            //foreach (string a in name)
            //{
            //    Console.WriteLine(a);
            //} 
            #endregion

            #region combined object & collection initialization
            //List<Demo1> listDemoObject = new List<Demo1>() {
            //new Demo1() { _id = 101, _name = "neha", _description = "pune" },
            //new Demo1(){_id=102,_name="pooja",_description="mumbai"}
            //};
            //foreach (Demo1 demo in listDemoObject)
            //{
            //    Console.WriteLine($"id={demo._id},name={demo._name},desciption={demo._description}");
            //} 
            #endregion
           

        }
        public class Emp
        {
            public int Eid { get; set; }
            public string Ename { get; set; }
            public bool isActive { get; set; }
            public double Salary { get; set; }
            public DateTime Doj { get; set; }
            public List<string> Projects { get; set; }
            public Demo demo { get; set; }
        }
        public class Demo1
        {
            public int _id;
            public string _name;
            public string _description;

        }
        public class Holder
        {
            public int? Id { get; set; }
            public string? Name { get; set; }
            public string Address { get; set; }
        }
        public class Test
        {
            public object GetSomething(Nullable<int>choice)
            {
                if(choice==1)
                {
                    return 100;
                }
                else if(choice==2)
                {
                    return new Emp() { Eid = 1, Ename = "neha", isActive = false };
                }
                else
                {
                    return null;
                }
            }
        }
    }
}

