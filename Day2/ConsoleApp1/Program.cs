
namespace ExceptionHandling;

internal class Program
{
    static void Main(string[] args)
    {
        try
        {
            Console.WriteLine("enter the first no:");
            int no = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("enter the second no:");
            int no1 = Convert.ToInt32(Console.ReadLine());
            if (no1 == 0)
            {
                throw new MyCustomException($"second no can not be zero");
            }
            int divResult = no / no1;
            Console.WriteLine($"result:{divResult}");
        }
        catch (MyCustomException obj)
        {
            Console.WriteLine(obj.MyMessage);
        }
        catch (DivideByZeroException e)
        {
            Console.WriteLine($"---{e.Message}");
        }
        catch(Exception e)
        {
            Console.WriteLine(e.Message);
        }

    }

}
public class MyCustomException:Exception
{
    public string MyMessage{ get; set; }
    public MyCustomException(string msg)
    {
        MyMessage = msg;
    }
}
