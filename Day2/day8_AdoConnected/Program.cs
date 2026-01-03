using Microsoft.Data.SqlClient;
using static System.Net.Mime.MediaTypeNames;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace day8_AdoConnected
{
    internal class Program
    {
        static void Main(string[] args)
        {
           string constr = "Data Source = (LocalDB)\\MSSQLLocalDB; Initial Catalog = Test; Integrated Security = True";
            #region select query
            //// select query
            //SqlConnection con = new SqlConnection(constr);
            //string selectquery = "select * from Emp";

            //SqlCommand scmd = new SqlCommand();

            //scmd.CommandType = System.Data.CommandType.Text;
            //scmd.CommandText = selectquery;
            //scmd.Connection=con;

            //con.Open();
            //SqlDataReader reader = scmd.ExecuteReader();
            //while (reader.Read())
            //{
            //    int id = Convert.ToInt32(reader["Id"]);
            //    string name = Convert.ToString(reader["Name"]);
            //    string addr = Convert.ToString(reader["Address"]);
            //    Console.WriteLine($"Id: {id} Name: {name} Address: {addr}");
            //}
            //con.Close(); 
            #endregion

            #region Insert Query
            //SqlConnection conn = new SqlConnection(constr);
            //Console.WriteLine("enter name");
            //string nm = Console.ReadLine();
            //Console.WriteLine("enter address");
            //string addr = Console.ReadLine();

            //string insertquery = $"insert into Emp (Name,Address) Values('{nm}','{addr}')";

            //SqlCommand scmd = new SqlCommand();
            //scmd.CommandType = System.Data.CommandType.Text;
            //scmd.CommandText = insertquery;
            //scmd.Connection = conn;
            //conn.Open();
            //int noOfRowsAffected = scmd.ExecuteNonQuery();

            //if (noOfRowsAffected > 0)
            //{
            //    Console.WriteLine("records inserted successfully");
            //}
            //else
            //{
            //    Console.WriteLine("records not inserted");
            //}
            //    conn.Close();


            #endregion

            #region Update Query
            //SqlConnection conn = new SqlConnection(constr);
            //Console.WriteLine("enter id to be updated");
            //int id = Convert.ToInt32(Console.ReadLine());

            //Console.WriteLine("enter name");
            //string nm = Console.ReadLine();
            //Console.WriteLine("enter address");
            //string addr = Console.ReadLine();

            //string updatequery = $"Update Emp set Name='{nm}',Address='{addr}' where Id={id}";

            //SqlCommand scmd = new SqlCommand(updatequery,conn);

            //conn.Open();
            //int noOfRowsAffected = scmd.ExecuteNonQuery();

            //if (noOfRowsAffected > 0)
            //{
            //    Console.WriteLine("records updated successfully");
            //}
            //else
            //{
            //    Console.WriteLine("records not updated");
            //}
            //conn.Close();
            #endregion


            #region Delete Query
            SqlConnection conn = new SqlConnection(constr);
            Console.WriteLine("enter id to be deleted");
            int id = Convert.ToInt32(Console.ReadLine());



            string deletequery = $"delete from Emp where Id = {id}";

            SqlCommand scmd = new SqlCommand(deletequery, conn);

            conn.Open();
            int noOfRowsAffected = scmd.ExecuteNonQuery();

            if (noOfRowsAffected > 0)
            {
                Console.WriteLine("records deleted successfully");
            }
            else
            {
                Console.WriteLine("records not deleted");
            }
            conn.Close();
            #endregion
        }
    }
}
