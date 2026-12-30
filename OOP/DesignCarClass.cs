// Design Car Class
// https://www.geeksforgeeks.org/problems/design-a-car-class--145844/1
using System;

class GFG
{
    static void Main(string[] args)
    {
        string brand = Console.ReadLine();
        string model = Console.ReadLine();
        int year = int.Parse(Console.ReadLine());
        Car car = new Car(brand, model, year);
        car.displayDetails();
    }
}

class Car
{
    public string brand;
    public string model;
    public int year;

    public Car(string brand, string model, int year)
    {
        this.brand = brand;
        this.model = model;
        this.year = year;
    }

    public void displayDetails()
    {
        Console.WriteLine("Car Details:");
        Console.WriteLine("Brand: " + brand);
        Console.WriteLine("Model: " + model);
        Console.WriteLine("Year: " + year);
    }
}
