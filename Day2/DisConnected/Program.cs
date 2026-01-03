
using Microsoft.Data.SqlClient;
using System.Data;

namespace DisConnected
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string conn = "Data Source=(LocalDB)\\MSSQLLocalDB;Initial Catalog=DOTNet;Integrated Security=True;";
            SqlConnection sqlconn = new SqlConnection(conn);
            SqlDataAdapter data = new SqlDataAdapter("select * from Emp", conn);
            data.MissingSchemaAction = MissingSchemaAction.AddWithKey;
            //DataSet d = new DataSet();
            //data.Fill(d, "Emp");
            //foreach(DataRow row in d.Tables["Emp"].Rows)
            //{
            //    int id = Convert.ToInt32(row["Id"]);
            //    string nm = row["name"].ToString();
            //    string add = row["address"].ToString();
            //    Console.WriteLine($"id={id},name={nm},address={add}");

            //}

            SqlCommandBuilder br = new SqlCommandBuilder(data);
            //DataSet ds = new DataSet();
            //data.Fill(ds, "Emp");
            //ds.GetXml();
            //Console.WriteLine("enter the name:");
            //string nm = Console.ReadLine();
            //Console.WriteLine("enter the address:");
            //string address = Console.ReadLine();
            //DataRow row = ds.Tables["Emp"].NewRow();
            //row["name"] = nm;
            //row["address"] = address;
            //ds.Tables["Emp"].Rows.Add(row);
            //data.Update(ds, "Emp");
            //Console.WriteLine("data inserted");

            DataSet d = new DataSet();
            data.Fill(d, "Emp");
            Console.WriteLine("Enter Id to delete");
            int id=Convert.ToInt32(Console.ReadLine());
            foreach(DataRow row in d.Tables["Emp"].Rows)
            {
                int id1 = Convert.ToInt32(row["Id"]);

                if (id1 == id)
                {
                    row.Delete();
                    Console.WriteLine("data deleted");
                }
                //    Console.WriteLine("Enter Name to update");
                //    string nm=Console.ReadLine();

                //    Console.WriteLine("Enter address to update");
                //    string address = Console.ReadLine();
                //    row["name"] = nm;
                //    row["address"]= address;
                data.Update(d, "Emp");
                //    Console.WriteLine("Updated Sccuessfully");
                //}
            }




        }
    }
}
