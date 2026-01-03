using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace day5_Reflection
{
    internal class Class1
    {
        //static void Main(string[] args)
        //{
        //    string assemblyPath = @"C:\Users\IET\Desktop\MS .Net\Day2\CMath\bin\Debug\net8.0\day5_CMath.dll";

        //    Assembly asm = Assembly.LoadFrom(assemblyPath);
        //    Type[] allTypes = asm.GetTypes();

        //    for (int i = 0; i < allTypes.Length; i++)
        //    {
        //        Type type = allTypes[i];
        //        Console.WriteLine(type.FullName);
        //        Console.WriteLine(type.Name);
        //        Console.WriteLine(type.IsAbstract.ToString());

        //        MethodInfo[] allMethods  = type.GetMethods();
        //        for (int j = 0; j < allMethods.Length; j++)
        //        {
        //            MethodInfo m = allMethods[j];
        //            Console.WriteLine($"{m.Name} , {m.ReturnType.ToString()}" );
        //        }
        //    }
        //}
    }
}
