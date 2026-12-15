using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BuilderPattern;
public class OfficeComputerBuilder : IComputerBuilder
{
    private Computer _computer = new Computer();
    public Computer GetComputer()
    {
        return _computer;
    }

    public void SetCase()
    {
        _computer.Case = "Dell OptiPlex 7090";
    }

    public void SetCPU()
    {
        _computer.CPU = "Intel Core i5-12400";
    }

    public void SetGraphicsCard()
    {
        _computer.GraphicsCard = "Integrated Graphics";
    }

    public void SetPowerSupply()
    {
        _computer.PowerSupply = "500W";
    }

    public void SetRAM()
    {
        _computer.RAM = "16GB DDR4-3200";
    }

    public void SetStorage()
    {
        _computer.Storage = "1TB SSD";
    }
}
