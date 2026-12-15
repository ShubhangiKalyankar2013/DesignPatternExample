using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BuilderPattern;
public class GamingComputerBuilder : IComputerBuilder
{
    private Computer _computer = new Computer();
    public Computer GetComputer()
    {
        return _computer;
    }

    public void SetCase()
    {
        _computer.Case = "Cooler Master MasterCase H500";
    }

    public void SetCPU()
    {
        _computer.CPU = "Intel Core i9-13900K";
    }

    public void SetGraphicsCard()
    {
        _computer.GraphicsCard = "NVIDIA GeForce RTX 4090";
    }

    public void SetPowerSupply()
    {
        _computer.PowerSupply = "Corsair RM1000x";
    }

    public void SetRAM()
    {
        _computer.RAM = "32GB DDR5-6000";
    }

    public void SetStorage()
    {
        _computer.Storage = "2TB NVMe SSD";
    }
}
