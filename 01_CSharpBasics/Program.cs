// See https://aka.ms/new-console-template for more information
Console.WriteLine("Hello, World!");

A obj1 = new B();
obj1.Show();
A obj2 = new C();
obj2.Show();
A obj3 = new D();
obj3.Show();

B obj = (B)obj1;
obj.Show();

public abstract class A
{
    public abstract void Show();
}

public class B : A
{
    public override void Show()
    {
        Console.WriteLine("B Show");
    }
}

public class C : A
{
    public override void Show()
    {
        Console.WriteLine(" C Show");
    }
}

public class D : B
{
    public override void Show()
    {
        Console.WriteLine(" D sShow");
    }
}