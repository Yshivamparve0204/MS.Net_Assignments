// See https://aka.ms/new-console-template for more information
Console.WriteLine("Hello, World!");
MyClass m = new MyClass();
m.Display();
Console.WriteLine(m.a);
m.Set(20);
m.Get();

Console.WriteLine(m.Get());

public class MyClass
{
    int a=10;
    public void Set(int a)
    {
        this.a = a;
    }
    public int Get()
    {
        return a;
    }
    public void Display()
    {
        Console.WriteLine("hi welocme to dot net ");
    }
}