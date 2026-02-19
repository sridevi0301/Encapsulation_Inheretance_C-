using System;
public class Vehicle
{
    public void Start()
    {
        Console.WriteLine("Car is in Start mode.");
    }
}
public class Car : Vehicle
{
    public string Model { get; set;}
    public string Brand { get; set;}
    public void Drive()
    {
        Console.WriteLine("Car is in Drive mode.");
    }
    public void Showdetails()
    {
        Console.WriteLine($"Details: {Model} ,{Brand}");
    }
}
public class Program
{
    public static void Main()
    {
        Console.Write("Enter the model: ");
        string model = Console.ReadLine();
        Console.Write("Enter the brand: ");
        string brand = Console.ReadLine();
        Car c1 = new Car();
        c1.Model = model;
        c1.Brand = brand;
        c1.Start();
        c1.Drive();
        c1.Showdetails();
    }
}
