using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BuilderPattern;
public class ComputerDirector
{
    private readonly IComputerBuilder _builder;

    public ComputerDirector(IComputerBuilder builder)
    {
        _builder = builder;
    }

    public void BuildComputer()
    {
        _builder.SetCase();
        _builder.SetCPU();
        _builder.SetGraphicsCard();
        _builder.SetPowerSupply();
        _builder.SetRAM();
        _builder.SetStorage();
    }

    public Computer GetComputer()
    {
        return _builder.GetComputer();
    }
}
