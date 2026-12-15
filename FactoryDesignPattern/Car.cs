namespace FactoryDesignPattern;
public class Car : Ivehicle
{
    public void Manufacture()
    {
        Console.WriteLine("Car is being manufactured.");
    }
}

public class Bike : Ivehicle
{
    public void Manufacture()
    {
        Console.WriteLine("Bike is being manufactured.");
    }
}

public class Truck : Ivehicle
{
    public void Manufacture()
    {
        Console.WriteLine("Truck is being manufactured");
    }
}
