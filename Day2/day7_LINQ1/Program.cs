using System.Reflection.Metadata.Ecma335;

namespace day7_LINQ1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Predicate
            //Predicate<int> _even = x => x % 2 == 0;
            //Predicate<int> _odd = x => x % 2 != 0;

            //Console.WriteLine("enter a number");
            //int no = Convert.ToInt32(Console.ReadLine());

            //var evenRes = _even(no);
            //var oddRes = _odd(no);

            //Console.WriteLine($"even {evenRes} odd {oddRes}"); 
            #endregion

            #region Action 
            //Action actiondel = new Action(delegate ()
            //{
            //    Console.WriteLine("hello guys");
            //});

            //Action actiondel = delegate ()
            //{
            //    Console.WriteLine("hello guys");
            //};

            //Action actiondel = ()=> Console.WriteLine("hello guys");

            //actiondel(); 
            #endregion


            #region Func
            //Func<int> f1 = delegate ()
            //{
            //    return 1;
            //};

            //Func<string> f1 = delegate ()
            //{
            //    return "shivam parve";
            //};

            //Func<double> f1 = () => { return 22.22; };
            //var result = f1();
            //Console.WriteLine(result); 
            #endregion


            //Func<int,bool> del5 = new Func<int,bool>(check);
            //.....................................................

            //Func<int,bool> del = new Func<int,bool> (delegate (int x)
            //{
            //    return x % 2 == 0;
            //});
            //bool result = del(12);
            //Console.WriteLine(result);
            //.......................................................

            //Func<int, bool> del = new Func<int, bool> (x=> x % 2 == 0);
            //bool result = del(13);
            //Console.WriteLine(result);

            //........................................................

            //Predicate<int> _predicate1 = x => x % 2 == 0;
            //Predicate<int> _predicate2 = x => x % 2 != 0;
            //Predicate<int> _predicate3 = x => x % 2 > 10;

            //Func<int, bool> del5 = new Func<int, bool>(_predicate1);
            //bool result = del5(10);
            //Console.WriteLine(result);


      

            #region  in bulit where and select method
            //int[] arr = { 1, 2, 4, 5, 6, 7, 2, 9 };
            //Console.WriteLine($"max {arr.Max()} sum {arr.Sum()}");
            //// ....................................................

            //Predicate<int> _predicate1 = x => x % 2 == 0;
            //Func<int, bool> f1 = new Func<int, bool>(_predicate1);
            //var result = arr.Where(f1);
            //foreach (var ele in result)
            //{
            //    Console.WriteLine(ele);
            //}
            ////.........................................................
            //Func<int, int> f2 = new Func<int, int>(x => x * 2);
            //var doubarr = arr.Select(f2);
            //foreach (var ele in doubarr)
            //{
            //    Console.WriteLine(ele);
            //}

            ////.........................................................
            //var result2 = arr.Select(x => x * 2).Where<int>(x => x % 2 == 0);
            //foreach(var ele in result2)
            //{
            //    Console.WriteLine($"{ele}");

            //} 
            #endregion


        }

        //private static bool check(int arg)
        //{
        //    return arg % 2 == 0;
        //}
    }
}
