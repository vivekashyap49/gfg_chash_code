// Inheritance in OOP
// Provisional: exact C# problem contract unavailable.
using System;

class GFG
{
    static void Main(string[] args)
    {
        string[] input = Console.In.ReadToEnd().Split(
            (char[])null, StringSplitOptions.RemoveEmptyEntries);
        int id = int.Parse(input[0]);
        int salary = int.Parse(input[1]);
        int sales = int.Parse(input[2]);
        Employee e = new Employee(id, salary);
        SalesEmployee s = new SalesEmployee(id, salary, sales);
        Console.WriteLine(e.id + " " + e.salary);
        Console.WriteLine(s.id + " " + s.salary + " " + s.sales);
    }
}

class Employee
{
    public int id;
    public int salary;

    public Employee(int id, int salary)
    {
        this.id = id;
        this.salary = salary;
    }
}

class SalesEmployee : Employee
{
    public int sales;

    public SalesEmployee(int id, int salary, int sales) : base(id, salary)
    {
        this.sales = sales;
    }
}
