using AbstractFactoryDesignPattern.Interface;

namespace AbstractFactoryDesignPattern.ConcreteClasses;
public class HPLaptop : IDevice
{
    public void GetDetails()
    {
        Console.WriteLine("HP Laptop: Model - HP Spectre x360, RAM - 16GB, Storage - 512GB SSD");
    }
}
