// Multilevel Inheritance in OOP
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
        int bonus = int.Parse(input[2]);
        Manager m = new Manager(id, salary, bonus);
        Console.WriteLine(m.id + " " + m.salary + " " + m.bonus);
    }
}

class Person
{
    public int id;

    public Person(int id)
    {
        this.id = id;
    }
}

class Employee : Person
{
    public int salary;

    public Employee(int id, int salary) : base(id)
    {
        this.salary = salary;
    }
}

class Manager : Employee
{
    public int bonus;

    public Manager(int id, int salary, int bonus) : base(id, salary)
    {
        this.bonus = bonus;
    }
}
