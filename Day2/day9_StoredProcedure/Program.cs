using Microsoft.Data.SqlClient;
using System.Data.Common;
using static System.Net.Mime.MediaTypeNames;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace day9_StoredProcedure
{
    internal class Program
    {
        static void Main(string[] args)
        {
          string connectionstring = "Data Source = (LocalDB)\\MSSQLLocalDB; Initial Catalog = Test; Integrated Security = True";
            //InsertDepartment(connectionstring,"Development");
            InsertEmployee(connectionstring, "shivam", 1);
            Console.WriteLine("done.");
        }

        public static void InsertDepartment(string connectionstring, string deptName)
        {
            using (SqlConnection con = new SqlConnection(connectionstring))
            {
                con.Open();

               using(SqlCommand scmd = new SqlCommand())
                {
                    scmd.CommandType = System.Data.CommandType.StoredProcedure;
                    scmd.CommandText = "InsertDepartment";
                    scmd.Connection = con;
                    scmd.Parameters.AddWithValue("@DepartmentName", deptName);
                    scmd.ExecuteNonQuery();
                }
            }
        }

        public static void InsertEmployee(string connectionstring, string empName, int deptno)
        {
            using (SqlConnection con = new SqlConnection(connectionstring))
            {
                con.Open();
                using (SqlCommand scmd = new SqlCommand("InsertEmployee", con))
                {
                    scmd.CommandType= System.Data.CommandType.StoredProcedure;
                    scmd.Parameters.AddWithValue("@EmployeeName", empName);
                    scmd.Parameters.AddWithValue("@DepartmentId", deptno);
                    scmd.ExecuteNonQuery();
                }
            }
        }

    }
   
}
