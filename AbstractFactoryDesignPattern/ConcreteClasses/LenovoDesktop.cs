using AbstractFactoryDesignPattern.Interface;

namespace AbstractFactoryDesignPattern.ConcreteClasses;
public class LenovoDesktop : IDevice
{
    public void GetDetails()
    {
        Console.WriteLine("Lenovo Desktop: Model - Lenovo IdeaCentre 5, RAM - 8GB, Storage - 1TB HDD");
    }
}
