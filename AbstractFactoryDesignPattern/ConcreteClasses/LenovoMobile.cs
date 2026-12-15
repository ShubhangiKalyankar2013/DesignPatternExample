using AbstractFactoryDesignPattern.Interface;

namespace AbstractFactoryDesignPattern.ConcreteClasses;
public class LenovoMobile : IDevice
{
    public void GetDetails()
    {
        Console.WriteLine("Lenovo Mobile: Model - Lenovo K12 Pro, RAM - 4GB, Storage - 64GB");
    }
}
