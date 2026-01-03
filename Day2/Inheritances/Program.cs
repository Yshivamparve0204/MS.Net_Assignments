namespace Inheritances
{
    
    class A
    {
       public void add(int a,int b)
        {
            int c = a + b;
            Console.WriteLine(c);
        }

        public virtual int multi(int a,int b)
        {
            return a * b;
        }
        
    }
    class Base : A
    {
        public void Sub(int a,int b)
        {
            int c = a - b;
            Console.WriteLine(c);
        }
        public new void add(int a,int b)
        {
            Console.WriteLine(a + b+10);
        }
        public override int multi(int a, int b)
        {
            return a * b;
        }
    }
    
}
