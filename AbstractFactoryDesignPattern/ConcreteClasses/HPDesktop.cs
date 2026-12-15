using AbstractFactoryDesignPattern.Interface;

namespace AbstractFactoryDesignPattern.ConcreteClasses;
public class HPDesktop : IDevice
{
    public void GetDetails()
    {
        Console.WriteLine("HP Desktop: Model - HP Pavilion, RAM - 16GB, Storage - 512GB SSD");
    }
}
