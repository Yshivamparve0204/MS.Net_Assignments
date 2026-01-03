
internal class Program
{
    private static void Main(string[] args)
    {

        #region MyRegion
        // for loop
        for (int ii = 0; ii < 10; ii++)
        {
            Console.Write(ii + " ");
        }
        Console.WriteLine();


        //while loop
        int i = 5;
        while (i < 10)
        {
            Console.Write(i + " ");
            i++;
        }
        Console.WriteLine();

        //do while  loop
        int j = 1;
        do
        {
            Console.WriteLine("shivam");
            j++;
        } while (j < 8);
        #endregion


        // if else
        if (5 == 5)
        {
            Console.WriteLine("in if block..");
        }
        else
        {
            Console.WriteLine("in else block..");
        }

        // if-elseif-else
        int a = 10;
        int b = 20;
        int c = 5;

        if (a > b && a > c)
        {
            Console.WriteLine("a is greater");
        }
        else if (b > a && b > c)
        {
            Console.WriteLine("b is greater");
        }
        else
        {
            Console.WriteLine("c is greater");
        }
    }
}