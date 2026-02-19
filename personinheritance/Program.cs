using System;
public class Person
{
    public string Name{get; set;}
    public int Age{get; set;}
    public void InputDetails()
    {
       Console.Write("Enter the Name: ");
       Name = Console.ReadLine();
       Console.Write("Enter Age: ");
       Age = Convert.ToInt32(Console.ReadLine());
    }
}
public class Student:Person
{
    public int RollNo{get; set;}
    public double Marks{get; set;}
    public void InputStudentDetails()
    {
        Console.Write("Enter the RollNo: ");
        RollNo = Convert.ToInt32(Console.ReadLine());
        Console.Write("Enter the Marks: ");
        Marks = Convert.ToDouble(Console.ReadLine());
    }
    public void ShowDetails()
    {
        Console.WriteLine($"Name: {Name}, Age: {Age}, RollNo: {RollNo}, Marks: {Marks}");   
    }
}
public class Program
{

    public static void Main(string[] args)
    {
        Student h1 = new Student();
        h1.InputDetails();
        h1.InputStudentDetails();
        h1.ShowDetails();
    }
}