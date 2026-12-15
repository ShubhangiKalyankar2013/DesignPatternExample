namespace AbstractFactoryDesignPattern.Interface;
public interface IDeviceFactory
{
    IDevice CreateMobile();
    IDevice CreateDesktop();
    IDevice CreateLaptop();
}
