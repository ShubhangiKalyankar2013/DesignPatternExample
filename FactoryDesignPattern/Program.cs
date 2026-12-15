using FactoryDesignPattern.FactoryMethod;
using FactoryDesignPattern.SimpleFactory;

namespace FactoryDesignPattern;

internal class Program
{
    static void Main(string[] args)
    {
        VehicleFactory factory = new VehicleFactory();

        Ivehicle car = factory.CreateVehicle("Car");
        car.Manufacture();

        Ivehicle bike = factory.CreateVehicle("Bike");
        bike.Manufacture();

        Ivehicle truck = factory.CreateVehicle("Truck");
        truck.Manufacture();

        //Simple Factory
        string type = "standard";
        BurgerFactory burgerFactory = new BurgerFactory();
        var burger = burgerFactory.CreateBurger(type);
        burger.Prepare();

        //Factory method

        IBurgerFactory burgerFactory1 = new KingBurger();
        var burger1 = burgerFactory1.CreateBurger(type);
        burger1.Prepare();
    }
}
