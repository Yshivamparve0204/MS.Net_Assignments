using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace day5_Reflection
{
    internal class Class2
    {
        //static void Main(string[] args)
        //{
        //    string assemblyPath = @"C:\Users\IET\Desktop\MS .Net\Day2\CMath\bin\Debug\net8.0\day5_CMath.dll";
        //    Assembly asm = Assembly.LoadFrom(assemblyPath);
        //    Type[] allTypes = asm.GetTypes();
        //    for (int i = 0; i < allTypes.Length; i++)
        //    {
        //        Type type = allTypes[i];
        //        string methodSignature = "";

        //        MethodInfo[] allMethods = type.GetMethods();
        //        for (int j = 0; j < allMethods.Length; j++)
        //        {
        //            MethodInfo method = allMethods[j];

        //            methodSignature = method.ReturnType.ToString() + " " + method.Name + "(";

        //            ParameterInfo[] allpara = method.GetParameters();
        //            for (int k = 0; k < allpara.Length; k++)
        //            {
        //                ParameterInfo para = allpara[k];
        //                methodSignature += para.ParameterType.ToString() + " " + para.Name + ",";

        //            }
        //            methodSignature = methodSignature.TrimEnd(',') + ")";
        //            Console.WriteLine(methodSignature);
        //        }
        //    }

        //}
    }
}
