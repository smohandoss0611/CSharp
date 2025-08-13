// See https://aka.ms/new-console-template for more information
Person p = new Person();
p.Name = "Selva";
Console.WriteLine(p.Name);
Console.WriteLine("Hello, World!");

Animal a = new Dog();
a.Eat();
((Dog)a).Bark();

Vehicle myCar = new Car();
myCar.StartEngine();
class Person
{
    private string name;
    public string Name
    {
        get { return name; }
        set
        {
            if (!string.IsNullOrEmpty(value))
            {
                name = value;
            }
        }
    }
}

class Animal
{
    public void Eat()
    {
        Console.WriteLine("Eat");
    }
    public virtual void Speak()
    {
        Console.WriteLine("Animal Speaks");
    }
}

class Dog : Animal
{
    public void Bark()
    {
        Console.WriteLine("Bark");
    }
    public override void Speak()
    {
        Console.WriteLine("Dog Barks");
    }
}

abstract class Vehicle
{
    public abstract void StartEngine();
}
class Car : Vehicle
{
    public override void StartEngine()
    {
        Console.WriteLine("Car Engine Started");
    }
}