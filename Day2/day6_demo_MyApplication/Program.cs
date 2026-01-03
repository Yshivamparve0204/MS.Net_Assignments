using day6_BVS;

using System.Reflection;
using System.Runtime.Serialization;

namespace day6_demo_MyApplication
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string asmPath = @"C:\Users\IET\Desktop\MS .Net\Day2\day6_EmpLib\bin\Debug\net8.0\day6_EmpLib.dll";
            Assembly asm = Assembly.LoadFrom(asmPath);
            Type[] allTypes = asm.GetTypes();
            for (int i = 0; i < allTypes.Length; i++)
            {
                Type type = allTypes[i];
                Attribute[] allAttribute = type.GetCustomAttributes().ToArray();
                for (int j = 0; j < allAttribute.Length; j++)
                {
                    Attribute attr = allAttribute[j];
                    if(attr is BVS)
                    {
                        BVS bvsAttr = attr as BVS;
                       Console.WriteLine($"Class: {type.Name} is developed by {bvsAttr.developerName} of company {bvsAttr.companyName}");

                    }
                    if(attr is SerializableAttribute)
                    {
                        Console.WriteLine($"Class {type.Name} is marked as serilizable");
                    }
                }
               


            }
        }
    }
}
