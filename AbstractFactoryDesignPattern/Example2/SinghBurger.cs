using AbstractFactoryDesignPattern.Example2.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AbstractFactoryDesignPattern.Example2;
internal class SinghBurger : IMealFactory
{
    public IBurger CreateBurger(string type)
    {
        switch (type) {
            case "basic":
                return new BasicBurger();
            case "standard":
                return new StandardBurger();
            default:
                throw new ArgumentException("Invalid type");
        }
    }

    public IGarlicBread CreateGarlicBrad(string type)
    {
        switch (type) {
            case "basic":
                return new BasicGarlicBread();
            case "cheese":
                return new CheeseGarlicBread();
            default:
                throw new ArgumentException("Invalid type");
        }
    }
}
