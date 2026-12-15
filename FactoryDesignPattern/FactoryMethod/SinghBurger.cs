using FactoryDesignPattern.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FactoryDesignPattern.FactoryMethod;
internal class SinghBurger : IBurgerFactory
{
    public IBurger CreateBurger(string type)
    {
        return type switch
        {
            "basic" => new BasicBurger(),
            "standard" => new StandardBurger(),
            "premium" => new StandardBurger(),
            _ => throw new ArgumentException("Invalid type"),
        };
    }
}
