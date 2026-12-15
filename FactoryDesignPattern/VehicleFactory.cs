namespace FactoryDesignPattern;
public class VehicleFactory
{
    public Ivehicle CreateVehicle(string vehicleType)
    {
        switch (vehicleType)
        {
            case "Car":
                return new Car();
            case "Bike":
                return new Bike();
            case "Truck":
                return new Truck();
            default:
                throw new ArgumentException("Invalid vehicle type.");
        }
    }
}
