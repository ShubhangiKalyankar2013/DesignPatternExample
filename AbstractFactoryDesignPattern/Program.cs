using AbstractFactoryDesignPattern.ConcreteFactory;
using AbstractFactoryDesignPattern.Example2;
using AbstractFactoryDesignPattern.Interface;

namespace AbstractFactoryDesignPattern;

internal class Program
{
    static void Main(string[] args)
    {
        //create a Lenovo factory
        IDeviceFactory lenovoFactory = new LenovoFactory();
        IDevice lenovoMobile = lenovoFactory.CreateMobile();
        IDevice lenovoDesktop = lenovoFactory.CreateDesktop();
        IDevice lenovoLaptop = lenovoFactory.CreateLaptop();

        lenovoMobile.GetDetails();
        lenovoDesktop.GetDetails();
        lenovoLaptop.GetDetails();

        //create a hp factory
        IDeviceFactory hpFactory = new HPFactory();
        IDevice hpMobile = hpFactory.CreateMobile();
        IDevice hpDesktop = hpFactory.CreateDesktop();
        IDevice hpLaptop = hpFactory.CreateLaptop();

        hpMobile.GetDetails();
        hpDesktop.GetDetails();
        hpLaptop.GetDetails();

        //Example 2
        string burgertype = "basic";
        string garlicBreadType = "cheese";

        IMealFactory mealFactory = new KingBurger();
        IBurger burger = mealFactory.CreateBurger(burgertype);
        IGarlicBread garlicBread = mealFactory.CreateGarlicBrad(garlicBreadType);

        burger.Prepare();
        garlicBread.prepare();

    }
}
