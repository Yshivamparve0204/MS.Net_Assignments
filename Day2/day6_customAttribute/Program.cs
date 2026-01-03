
using System.Reflection;
using day6_EmpLib;
using day6_CustomAttributes;

namespace day6_customAttribute
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string asmPath = @"C:\Users\IET\Desktop\MS .Net\Day2\day6_EmpLib\bin\Debug\net8.0\day6_EmpLib.dll";
            Assembly asm = Assembly.LoadFrom(asmPath);
            Type[] allTypes = asm.GetTypes();
            for(int i = 0; i < allTypes.Length; i++)
            {
                Type type = allTypes[i];
                string createTableQuery = "Create Table ";
                Attribute[] allAttributes = type.GetCustomAttributes().ToArray();
                for (int j = 0; j < allAttributes.Length; j++)
                {
                    Attribute attr = allAttributes[j];
                    if(attr is TableAttribute)
                    {
                     TableAttribute attribte = attr as TableAttribute;
                        createTableQuery = createTableQuery + attribte.TableName + " ( ";
                    }
                }

                PropertyInfo[] allProperties = type.GetProperties();
                for(int k = 0; k < allProperties.Length; k++)
                {
                    PropertyInfo prop = allProperties[k];
                    Attribute[] propattr = prop.GetCustomAttributes().ToArray();
                    for(int l = 0; l < propattr.Length; l++)
                    {
                        Attribute attr = propattr[l];
                        if(attr is ColumnAttribute)
                        {
                            ColumnAttribute col=  attr as ColumnAttribute;
                            createTableQuery = createTableQuery + col.ColumnName + " " + col.ColumnType + ",";
                        }
                    }
                }

                createTableQuery = createTableQuery.TrimEnd(',') + " );";
                Console.WriteLine(createTableQuery);

                string filepath = @"C:\Users\IET\Desktop\MS .Net\Day2\day6_customAttribute\Files\createquery.sql";
                File.WriteAllText(filepath, createTableQuery);
                Console.WriteLine("done");


            }


        }
    }
}
