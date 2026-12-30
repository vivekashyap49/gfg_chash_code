// Method Overriding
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
        Employee s = new SalesEmployee(id, salary, sales);
        Console.WriteLine(e.get_info());
        Console.WriteLine(s.get_info());
    }
}

class Employee
{
    protected int id;
    protected int salary;

    public Employee(int id, int salary)
    {
        this.id = id;
        this.salary = salary;
    }

    public virtual string get_info()
    {
        return "EmployeeID:" + id + " Salary:" + salary;
    }
}

class SalesEmployee : Employee
{
    private int sales;

    public SalesEmployee(int id, int salary, int sales = 0) : base(id, salary)
    {
        this.sales = sales;
    }

    public override string get_info()
    {
        return base.get_info() + " Sales:" + sales;
    }
}
