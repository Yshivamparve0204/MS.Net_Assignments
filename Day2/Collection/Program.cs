namespace Collection
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] arr = new int[4];
            arr[0] = 5;
            arr[1] = 6;
            arr[2] = 7;
            arr[3] = 8;
            for(int i=0;i<arr.Length;i++)
            {
                Console.WriteLine(arr[i]);
            }

        }
    }
}
