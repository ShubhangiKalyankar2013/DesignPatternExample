using AbstractFactoryDesignPattern.Interface;

namespace AbstractFactoryDesignPattern.ConcreteClasses;
public class LenovoLaptop : IDevice
{
    public void GetDetails()
    {
        Console.WriteLine("Lenovo Laptop: Model - Lenovo ThinkPad X1, RAM - 16GB, Storage - 512GB SSD");
    }
}
