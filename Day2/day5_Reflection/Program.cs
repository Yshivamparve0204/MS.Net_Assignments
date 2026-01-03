using System.Reflection;

namespace day5_Reflection
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string assemblyPath = @"C:\Users\IET\Desktop\MS .Net\Day2\CMath\bin\Debug\net8.0\day5_CMath.dll";

            Assembly asm = Assembly.LoadFrom(assemblyPath);

            Type[] allTypes = asm.GetTypes();
            for (int i = 0; i < allTypes.Length; i++)
            {
                Type type = allTypes[i];

                Object dynamicallyCreatedObject =asm.CreateInstance(type.FullName);

                string methodSignature = "";

                MethodInfo[] allMethods = type.GetMethods();
                for (int j = 0; j < allMethods.Length; j++)
                {
                    MethodInfo method = allMethods[j];

                    methodSignature = method.ReturnType.ToString() + " " + method.Name + "(";

                    ParameterInfo[] allpara = method.GetParameters();
                    for (int k = 0; k < allpara.Length; k++)
                    {
                        ParameterInfo para = allpara[k];
                        methodSignature += para.ParameterType.ToString() + " " + para.Name + ",";


                    }
                    Object[] inputvalues = new object[allpara.Length];

                    for(int p=0; p<inputvalues.Length; p++)
                    {
                        ParameterInfo para = allpara[p];
                        Console.WriteLine($"enter value for {para.Name} of type= {para.ParameterType.ToString()}");
                        inputvalues[p]= Convert.ChangeType(Console.ReadLine(),para.ParameterType);


                    }

                    methodSignature= methodSignature.TrimEnd(',')+")";
                    Console.WriteLine(methodSignature);

                    object? result = type.InvokeMember(
                        method.Name,
                        BindingFlags.Public |
                        BindingFlags.Instance |
                        BindingFlags.InvokeMethod,
                        null,
                        dynamicallyCreatedObject,
                        inputvalues
                        );
                    Console.WriteLine($"{method.Name}={result}");

                }

            }
        }
    }
}
