/*using System;

public class Car
{
    private string make;
    private string model;
    private int year;
    public string Make
    {
        get { return make; }
        set { make = value; }
    }

    public string Model
    {
        get { return model; }
        set { model = value; }
    }

    public int Year
    {
        get { return year; }
        set { year = value; }
    }

}

class Program
{
    static void Main()
    {
        Car myCar = new Car();
        myCar.Make = "Toyota";
        myCar.Model = "Corolla";
        myCar.Year = 2015;
        Console.WriteLine(myCar.Make);
        Console.WriteLine(myCar.Model);
        Console.WriteLine(myCar.Year);
    }
}*/

using System;

public class Car
{
    public string Make { get; set; }
    public string Model { get; set; }
    public int Year { get; set; }
}

class Program
{
    static void Main()
    {
        Car myCar = new Car();

        myCar.Make = "Toyota";
        myCar.Model = "Corolla";
        myCar.Year = 2015;

        Console.WriteLine(myCar.Make);
        Console.WriteLine(myCar.Model);
        Console.WriteLine(myCar.Year);
    }
}
