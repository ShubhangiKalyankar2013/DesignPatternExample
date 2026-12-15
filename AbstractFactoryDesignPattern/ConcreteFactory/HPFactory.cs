using AbstractFactoryDesignPattern.ConcreteClasses;
using AbstractFactoryDesignPattern.Interface;

namespace AbstractFactoryDesignPattern.ConcreteFactory;
public class HPFactory : IDeviceFactory
{
    public IDevice CreateDesktop()
    {
        return new HPDesktop();
    }

    public IDevice CreateLaptop()
    {
        return new HPLaptop();
    }

    public IDevice CreateMobile()
    {
        return new HPMobile();
    }
}
