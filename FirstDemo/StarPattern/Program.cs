namespace StarPattern
{
    internal class Program
    {
        static void Main(string[] args)
        {
            for (int i =1; i<=5; i++)
            {
                for(int j=1; j<=5-i; j++)
                {
                    Console.Write(" ");
                }
                for(int k = 1; k<=(2*i-1); k++)
                {
                    Console.Write("*");
                }
                Console.WriteLine();
            }

            for (int i = 5; i >=1 ; i--)
            {
                for (int j = 1; j <= (5-i+1); j++)
                {
                    Console.Write(" ");
                }

                for (int k = 1; k <= (2 * i - 1); k++)
                {
                    Console.Write("*");
                }
               
                Console.WriteLine();
            }
        }
    }
}