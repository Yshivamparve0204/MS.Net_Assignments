using System.Diagnostics.Contracts;


namespace _06day3_event_and_delegate
{
    public delegate void MyHandler(int marks);
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("enter your marks");
            Student student = new Student();
            student._pass += new MyHandler(student.studentPass);
            student._fail += new MyHandler(student.studentFail);

            student.marks= Convert.ToInt32(Console.ReadLine());
            student.triggerEvent(student.marks);
        }
    }

    public class Student
    {
        public event MyHandler _pass;
        public event MyHandler _fail;
        private int _marks;



        public int marks
        {
            set
            {
                _marks = value;
                //if (_marks > 40)
                //{
                //    _pass(_marks);

                //}
                //else
                //{
                //    _fail.Invoke(_marks);
                //}
            }
            get
            {
                return _marks;
            }
        }
            public void triggerEvent(int marks)
        {
            if (marks > 40)
            {
                _pass(_marks);
            }
            else
            {
                _fail.Invoke(_marks);
            }
        }

        public void studentPass(int marks)
        {
            Console.WriteLine($" congratualtions you have pass with {marks} marks");
        }
        public void studentFail(int marks)
        {
            Console.WriteLine($" congratualtions you have fail with {marks} marks");
        }

    }
        

   }
