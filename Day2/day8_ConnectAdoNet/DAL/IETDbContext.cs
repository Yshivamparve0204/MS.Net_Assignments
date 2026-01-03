using day8_ConnectAdoNet.Models;
using Microsoft.Data.SqlClient;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace day8_ConnectAdoNet.DAL
{
    internal class IETDbContext
    {
        string connectionstring = "Data Source=(LocalDB)\\MSSQLLocalDB;Initial Catalog=DOTNet;Integrated Security=True";
        public List<Emp> GetAllEmployees()
        {
            SqlConnection conn = new SqlConnection(connectionstring);
            SqlCommand cmd = new SqlCommand("select * from Emp", conn);
            conn.Open();
            SqlDataReader reader = cmd.ExecuteReader();
            List<Emp> list = new List<Emp>();
            while (reader.Read())
            {
                list.Add(new Emp()
                {
                    Id = Convert.ToInt32(reader["ID"]),
                    Name = Convert.ToString(reader["Name"]),
                    Address = Convert.ToString(reader["Address"])
                });
            }

            conn.Close();

            return list;


        }

        public List<Emp> getById(int id)
        {
            SqlConnection conn = new SqlConnection(connectionstring);
            string selectByIdQuery = $"select * from Emp where id ={id}";
            SqlCommand scmd = new SqlCommand(selectByIdQuery, conn);
            conn.Open();
            SqlDataReader reader = scmd.ExecuteReader();
            List<Emp> records = new List<Emp>();
            while (reader.Read())
            {
                records.Add(new Emp
                {
                    Id = Convert.ToInt32(reader["ID"]),
                    Name = reader["Name"].ToString(),
                    Address = reader["Address"].ToString()
                });
            }
            conn.Close();

            return records;
        } 

        public int insertQuery(Emp emp)
        {
            SqlConnection conn = new SqlConnection(connectionstring);
            string insertquery = $"insert into Emp (Name,Address) values('{emp.Name}', '{emp.Address}')";
            SqlCommand scmd = new SqlCommand(insertquery, conn);
            conn.Open();
            int rowsaffected = scmd.ExecuteNonQuery(); 
            conn.Close();
            return rowsaffected;
        }


        public int UpdateQuery(int id, string name, string address)
        {
            SqlConnection conn = new SqlConnection(connectionstring);
            string updatequery = $"update Emp set Name='{name}',Address='{address}' where Id ={id}";
            SqlCommand scmd = new SqlCommand(updatequery, conn);
            conn.Open();
            int rowsaffected = scmd.ExecuteNonQuery();
            conn.Close();
            return rowsaffected;
        }


        public int deleteQuery(int id)
        {
            SqlConnection conn = new SqlConnection(connectionstring);
            string deletequery = $"delete from Emp where Id ={id}";
            SqlCommand scmd = new SqlCommand(deletequery, conn);
            conn.Open();
            int rowsaffected = scmd.ExecuteNonQuery();
            conn.Close();
            return rowsaffected;
        }
    }
}
