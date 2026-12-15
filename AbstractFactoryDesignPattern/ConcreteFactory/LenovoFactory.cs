using AbstractFactoryDesignPattern.ConcreteClasses;
using AbstractFactoryDesignPattern.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AbstractFactoryDesignPattern.ConcreteFactory;
public class LenovoFactory : IDeviceFactory
{
    public IDevice CreateDesktop()
    {
        return new LenovoDesktop();
    }

    public IDevice CreateLaptop()
    {
        return new LenovoLaptop();
    }

    public IDevice CreateMobile()
    {
        return new LenovoMobile();
    }
}
