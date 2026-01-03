using Inheritance2.logic;

namespace Inheritance2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Person p = new Person();
            p.firstname = "abc";
            p.lastname = "pqr";
            Console.WriteLine(p);
            Console.WriteLine("name:{0}{1}", p.firstname, p.lastname);
            Employee e = new Employee();
            e.id = 1;
            Console.WriteLine("name:{2}{0}{1}", p.firstname, p.lastname, e.id);
        }
    }
}
