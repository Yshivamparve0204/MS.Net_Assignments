using EntityFrameWork.DAL;
using EntityFrameWork.Models;

namespace EntityFrameWork
{
    internal class Program
    {
        static void Main(string[] args)
        {
          IetDbContext context = new IetDbContext();
            while (true)
            {
                Console.WriteLine("enter your db operation choice:");
                Console.WriteLine("1.select 2.insert 3.update 4. delete");
                int ch = Convert.ToInt32(Console.ReadLine());
                switch (ch)
                {
                    case 1:
                        List<Employee>li=context.emps.ToList();
                        foreach(var e in li)
                        {
                            Console.WriteLine($"id={e.Id},name={e.Name},address={e.Address}");
                        }
                        break;
                    case 2:
                        Employee e1=new Employee();
                        Console.WriteLine("enter the name of emp:");
                       e1.Name=Console.ReadLine();
                        Console.WriteLine("enter the address:");
                        e1.Address = Console.ReadLine();
                        context.emps.Add(e1);
                        context.SaveChanges();

                        break;
                    case 3:
                        Console.WriteLine("enter the id to update:");
                        int idToUpdate = Convert.ToInt32(Console.ReadLine());
                        Employee empToBeUpdated = context.emps.Find(idToUpdate);
                        Console.WriteLine("name to update:");
                        empToBeUpdated.Name = Console.ReadLine();
                        Console.WriteLine("address to be update:");
                        empToBeUpdated.Address = Console.ReadLine();
                        context.SaveChanges();
                        break;
                    case 4:
                        Console.WriteLine("enter the id to delete:");
                        int idToBeDelete = Convert.ToInt32(Console.ReadLine());
                        Employee empIdToDelete = context.emps.Find(idToBeDelete);
                        context.emps.Remove(empIdToDelete);
                        context.SaveChanges();

                        break;
                    default :
                        Console.WriteLine("invalid choice");
                        break;

                        
                }
                Console.WriteLine("do you want continue?y/n");
                string choice = Console.ReadLine();
                if(choice=="n")
                {
                    break;
                }

            }
        }
    }
}
