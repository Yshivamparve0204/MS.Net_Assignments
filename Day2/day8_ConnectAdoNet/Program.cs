using day8_ConnectAdoNet.DAL;
using day8_ConnectAdoNet.Models;
using Microsoft.Data.SqlClient;

namespace day8_ConnectAdoNet
{
    internal class Program
    {
        static void Main(string[] args)
        {
           
            IETDbContext context = new IETDbContext();
            int noOfRowsAffected = 0;
            while (true)
            {
                Console.WriteLine("Enter db operation choice: 1.Select 2.Insert 3.Update 4.Delete 5.SelectById");
                int opchoice = Convert.ToInt32(Console.ReadLine());

                switch (opchoice)
                {
                    case 1:
                        var records = context.GetAllEmployees();
                        foreach(var emp in records)
                        {
                            Console.WriteLine($"Id: {emp.Id} Name: {emp.Name} Address: {emp.Address}");
                        }
                        break;

                    case 2:

                        Emp empToBeInserted = new Emp();

                        Console.WriteLine("enter name");
                        empToBeInserted.Name =Console.ReadLine();
                        Console.WriteLine("enter address");
                        empToBeInserted.Address = Console.ReadLine();

                        noOfRowsAffected = context.insertQuery(empToBeInserted);
                        if (noOfRowsAffected > 0)
                        {
                            Console.WriteLine("records inserted successfully");
                        }
                        else
                        {
                            Console.WriteLine("records not inserted");
                        }


                            break;

                    case 3:
                        Console.WriteLine("enter id");
                        int id = Convert.ToInt32(Console.ReadLine());
                        Console.WriteLine("enter name");
                        string name = Console.ReadLine();
                        Console.WriteLine("enter address");
                        string address = Console.ReadLine();

                        noOfRowsAffected = context.UpdateQuery(id,name,address);
                        if (noOfRowsAffected > 0)
                        {
                            Console.WriteLine("records updated  successfully");
                        }
                        else
                        {
                            Console.WriteLine("records not updated");
                        }


                        break;
                     

                    case 4:
                        Console.WriteLine("enter id");
                        int id1 = Convert.ToInt32(Console.ReadLine());

                        noOfRowsAffected = context.deleteQuery(id1);
                        if (noOfRowsAffected > 0)
                        {
                            Console.WriteLine("records deleted  successfully");
                        }
                        else
                        {
                            Console.WriteLine("records not deleted");
                        }
                        break;

                    case 5:
                        Console.WriteLine("enter id to be searched");
                        int id2 = Convert.ToInt32(Console.ReadLine());
                        var records1 = context.getById(id2);
                        foreach (var emp in records1)
                        {
                            Console.WriteLine($"Id: {emp.Id} Name: {emp.Name} Address: {emp.Address}");
                        }
                        break;
                    default:
                        Console.WriteLine("Invalid choice");
                        break;
                }

                Console.WriteLine("Do you Want to contiue? y/n");
                string snchoice = Console.ReadLine();
                if (snchoice == "n")
                { 
                    break;
                }
            }



        }
    }
}
