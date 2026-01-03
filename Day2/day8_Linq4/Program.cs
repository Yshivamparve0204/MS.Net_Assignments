namespace day8_Linq4

{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Emp> emps = new List<Emp>() {

                new Emp() { Id = 1, Name = "Ganesh", Address = "Pune" },
                new Emp() { Id = 2, Name = "Mitesh", Address = "Mumbai" },
                new Emp() { Id = 3, Name = "Suresh", Address = "Patna" },
                new Emp() { Id = 4, Name = "Prathmesh", Address = "Pune" },
                new Emp() { Id = 5, Name = "Naresh", Address = "Mumbai" },
                new Emp() { Id = 6, Name = "Jignesh", Address = "Puri" },
                new Emp() { Id = 7, Name = "Suyash", Address = "Nashik" },
                new Emp() { Id = 8, Name = "Durgesh", Address = "Pune" },
                new Emp() { Id = 9, Name = "Pritesh", Address = "Pune" }
            };

            Console.WriteLine("enter first character of city");
            string ch = Console.ReadLine().ToLower();

            //var filterBasedOnCity = new List<Emp>();

            //foreach (Emp emp in emps)
            //{
            //    if (emp.Address.ToLower().StartsWith(ch))
            //    {
            //        Console.WriteLine($"{emp.Id},{emp.Name},{emp.Address}");

            //    }
            //}

            //var result = from emp in emps
            //             select emp;

            //foreach (Emp emp in result)
            //{
            //    Console.WriteLine($"Id: {emp.Id} Name: {emp.Name} Address: {emp.Address}");
            //}



            //var filterResultByCity = from emp in emps
            //                         where emp.Address.ToLower().StartsWith(ch)
            //                         select emp;

            //emps.Add(new Emp() { Id = 20, Name = "Rakesh", Address = "Nashik" });

            //foreach (Emp emp in filterResultByCity)
            //{
            //    emp.getDetails();
            //}


            //var result = (from emp in emps
            //             where emp.Address.ToLower().StartsWith(ch)
            //             select emp).ToList();

            //emps.Add(new Emp() { Id = 20, Name = "Rakesh", Address = "Nashik" });

            //foreach (Emp emp in result)
            //{
            //    Console.WriteLine($"Emp {emp.Id}, {emp.Name}, {emp.Address}");
            //}


            //var result = (from emp in emps
            //              select(emp.Name,emp.Address)).ToList();


            //foreach(var emp in result)
            //{
            //    Console.WriteLine($"Emp {emp.Name}, {emp.Address}");
            //}


            var result = (from emp in emps
                          where emp.Address.ToLower().StartsWith(ch)
                          select new Holder(){ Hname = emp.Name,Haddress = emp.Address}).ToList();

           

            foreach(var emp in result)
            {
                Console.WriteLine($"Emp {emp.Hname}, {emp.Haddress}");
            }


        }
    }


    public class Holder
    {
        public int Hid { get; set; }
        public string Hname { get; set; }
        public string Haddress { get; set; }
    }
    public class Emp
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }


        public void getDetails()
        {
            Console.WriteLine($"Id {this.Id} Name {this.Name} Address {this.Address}");
        }
    }
}


