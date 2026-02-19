using System;
public class Person
{
    public string Name{get; set;}
    public Person(string name)
    {
       Name = name;
    }
}
public class Women : Person
{
    public string Gender{get; set;}
    public Women(string name,string gender):base(name)
    {
        Gender = gender;
    }
}
public class EmployeeId : Women
{
    public int Id{get; set;}
    public EmployeeId(string name,string gender,int id):base(name,gender)
    {
        
        Id = id;
    }
    public void ShowDetails()
    {
        Console.WriteLine($"Name: {this.Name}, Gender: {this.Gender}, Id: {Id}");
    }
}
public class Program
{
    public static void Main(string[] args)
    {
        EmployeeId i1 = new EmployeeId("Devi", "Female", 123);
        i1.ShowDetails();

    }
}