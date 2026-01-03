using System;
using System.Collections;
using System.Diagnostics.CodeAnalysis;

namespace CsharpFeatures
{
    internal class Program
    {
        public delegate bool MyDelegate(int no);
        static void Main(string[] args)
        {
            //Console.WriteLine("enter the no:");
            //int no = Convert.ToInt32(Console.ReadLine());
            #region Normal method call
            //var result = check(no);
            //if (result)
            //{
            //    Console.WriteLine($"{no} is greater than 10");
            //}
            //else
            //{

            //        Console.WriteLine($"{no}is not greater than 10");

            //} 
            #endregion
            #region using delegate to call check method
            //MyDelegate del = new MyDelegate(check);
            //var result = del(no);
            //if (result)
            //{
            //    Console.WriteLine($"{no} is greater than 10");
            //}
            //else
            //{
            //    Console.WriteLine($"{no} is not greater than 10");
            //}

            #endregion
            #region using Anonymous Methods with Mydelegate and delegate keyword: 

            //MyDelegate del = new MyDelegate(delegate (int no)
            //{
            //    return no > 10;
            //});
            //var result = del(no);
            //if (result)
            //{
            //    Console.WriteLine($"{no} is greater than 10");
            //}
            //else
            //{
            //    Console.WriteLine($"{no} is not greater than 10");
            //} 
            #endregion

            #region using delegate keyword
            //MyDelegate del = delegate (int no)
            //   {
            //       return no > 10;

            //   };
            //var result = del(no);
            //if (result)
            //{
            //    Console.WriteLine($"{no} is greater 10");
            //}
            //else
            //{
            //    Console.WriteLine($"{no} is not greater than 10");
            //} 
            #endregion
            #region lambda expression (=>goes to operator)

            //MyDelegate del = (int no) =>
            //{
            //    return no > 10;
            //};
            // MyDelegate del = no => no > 10;
            //if (del(no))
            //{
            //    Console.WriteLine($"{no} is greater than 10");
            //}
            //else
            //{
            //    Console.WriteLine($"{no} is not greater than 10");
            //}
            #endregion

            #region using predicate
            //Predicate<int> p = no => no > 10;
            //if (p(no))
            //{
            //    Console.WriteLine($"{no} is greater than 10");
            //}
            //else
            //{
            //    Console.WriteLine($"{no} is not greater than 10");
            //} 
            #endregion

            #region In-built Sum Extension Method and normal MySum Method
            int[] arr = new int[] { 1, 2, 3, 4, 5, 1 };
            //var result = arr.Sum();
            //Console.WriteLine($"sum={result}");

            //var result = MySum(arr);
            //Console.WriteLine($"sum={result}");

            //string[] name = new string[] { "happy ", "sad ", "angry " };
            //var result = MySum(name);
            //Console.WriteLine(result);
            //var result1 = name.Sum();

            #endregion

            #region Extension MEthods: Demo 01
            //Console.WriteLine("enter your email id:");
            //string? emailid = Console.ReadLine();
            //if (emailid != null)
            //{
            //    if (emailid.checkEmailId())
            //    {
            //        Console.WriteLine($"{emailid} is valid");
            //    }
            //    else
            //    {
            //        Console.WriteLine($"{emailid} invalid");
            //    }
            //} 
            #endregion

            //int[] arr1 = { 1, 2, 3, 4, 5, };
            //arr1[5] = 6;
            //foreach(int ele in arr1)
            //{
            //    Console.WriteLine(ele);
            //}
            //List<int> arrlist = new List<int>();
            //arrlist.Add();

            //int[] num = { 1, 2, 3, 4, 5, 6, 7 };
            //string[] days = { "mon", "tue", "wed", "thus", "fri", "sat", "sun" };
            //List<int> li = num.ConvertToList(1111);
            //foreach(var ele in li)
            //{
            //    Console.WriteLine($"{ele}");
            //}
            //List<string> li1 = days.ConvertToList(1112);
            //foreach (var ele1 in li1)
            //{
            //    Console.WriteLine($"{ele1}");
            //}

            customCollection customcollobj = new customCollection();
            customcollobj.addElement(20);
            customcollobj.addElement(30);
            customcollobj.addElement(40);


            var result = customcollobj.getElements; 
            for(int i = 0; i < result.Count; i++)
            {
                Console.WriteLine(result[i]);
            }


        }
                public static bool check(int no)
                {
                    return no > 10;
                }
        //custom sum method
        public static T MySum<T>(IEnumerable<T>arr)
        {
            dynamic sum = 0;
            foreach (var ele in arr)
            {
                sum += ele;

            }
            return sum;
        }
       
    }
    public static  class MyClass
    {
        public static bool checkEmailId(this string email)
        {
            return email.Contains("@gmail.com");
        }

        public static List<T> ConvertToList<T>(this IEnumerable<T> source,int nonsenseParameter)
        {
            List<T> list = new List<T>();
            foreach(var ele in source)
            {
                list.Add(ele);
            }
            Console.WriteLine($"nonsenseparameter value={nonsenseParameter}");
            return list;
        }
    }

    
    public class customCollection : IEnumerable
    {
        private ArrayList arr = new ArrayList();
        public ArrayList getElements
        {
            set
            {
                arr.Add(value);
            }
            get
            {
                return arr;
            }
        }
        public void addElement(int element)
        {
            arr.Add(element);
        }

        public IEnumerator GetEnumerator()
        {
           for(int i = 0; i < arr.Count; i++)
            {
                yield return arr[i];
            }
        }
    }
}
