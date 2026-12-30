// Encapsulation in OOP
// Provisional: exact C# problem contract unavailable.
using System;

class GFG
{
    static void Main(string[] args)
    {
        Person p = new Person();
        Console.WriteLine(p.getName());
        p.setName(Console.ReadLine());
        p.setAge(int.Parse(Console.ReadLine()));
        Console.WriteLine(p.getName());
        Console.WriteLine(p.getAge());
    }
}

class Person
{
    private string name = "Geeks";
    private int age = 10;

    public string getName() { return name; }
    public int getAge() { return age; }
    public void setName(string name) { this.name = name; }
    public void setAge(int age) { this.age = age; }
}
