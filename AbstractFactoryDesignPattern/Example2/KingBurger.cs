using AbstractFactoryDesignPattern.Example2.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AbstractFactoryDesignPattern.Example2;
internal class KingBurger : IMealFactory
{
    public IBurger CreateBurger(string type)
    {
        switch (type)
        {
            case "basic":
                return new BasicWheatBurger();
            case "standard":
                return new StandardWheatBurger();
            default:
                throw new ArgumentException("Invalid type");
        }
    }

    public IGarlicBread CreateGarlicBrad(string type)
    {
        switch (type)
        {
            case "basic":
                return new BasicWheatGarlicBread();
            case "cheese":
                return new CheeseWheatGarlicBread();
            default:
                throw new ArgumentException("Invalid type");
        }
    }
}
