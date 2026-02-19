using System;
public class Employee
{
    public string Name{get; set;}
    public int Salary {get; set;}
    public void InputDetails()
    {
        Console.Write("Enter the name: ");
        string Name = Console.ReadLine();
        Console.Write("Enter the Salary: ");
        int Salary = Convert.ToInt32(Console.ReadLine());
    }
}
public class Manager : Employee
{
    public int Bonus {get; set;}
    public void InputBonus()
    {
        Console.Write("Bonus: ");
        int bonus = Convert.ToInt32(Console.ReadLine()); 
    }
    public void ShowDetails()
    {
       int totalSalary = Salary + Bonus; 
       Console.WriteLine($"Employee: {Name}, Total Salary = {totalSalary}"); 
    }
 }
public class Program
{
    public static void Main(string[] args)
    {
        Manager m1 = new Manager();
        m1.InputDetails();
        m1.InputBonus();
        m1.InputShowDetails();
    }
}