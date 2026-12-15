using AbstractFactoryDesignPattern.Interface;

namespace AbstractFactoryDesignPattern.ConcreteClasses;
public class HPMobile : IDevice
{
    public void GetDetails()
    {
        Console.WriteLine("HP Mobile: Model - HP Elite x3, RAM - 4GB, Storage - 64GB");
    }
}
