using System;
public class Person
{
    public string Name{get; set;}
    public void InputPersonDetails()
    {
        Console.Write("Enter name: ");
        name = Console.ReadLine();
    }
}
public class Employee : Person
{
    public int Id{get; set;}
    public void InputEmployeeDetails()
    {
        Console.Write("Id: ");
        Id = Convert.ToInt32(Console.ReadLine());
    } 
}
public class Programmer : Employee
{
    public string ProgrammingLanguage{ get;  set; }
    public void InputProgrammerDetails()
    {
        Console.Write("ProgrammingLanguage: ");
        ProgrammingLanguage = Console.ReadLine();
    }
    public void ShowDetails()
    {
        Console.WriteLine($"Name: {Name} Id: {Id} ProgrammingLanguage: {ProgrammingLanguage}");
    }
}
public class Program
{
    public static void Main(string[] args)
    {
        Programmer p1 = new Programmer();
        p1.InputPersonDetails();
        p1.InputEmployeeDetails();
        p1.InputProgrammerDetails();
        p1.ShowDetails();
    }
}