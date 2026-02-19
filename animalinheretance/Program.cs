using System;
public class Animal
{
    public void Eat()
    {
        Console.WriteLine("Eating Animal.");
    }
}
public class Dog : Animal
{
    public void Bark()
    {
        Console.WriteLine("Barking Animal");
    }
}
public class Program
{
    public static void Main()
    {
        Dog d1 = new Dog();
        d1.Eat();
        d1.Bark();
    }
}