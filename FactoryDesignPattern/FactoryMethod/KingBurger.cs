using FactoryDesignPattern.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FactoryDesignPattern.FactoryMethod;
internal class KingBurger : IBurgerFactory
{
    public IBurger CreateBurger(string type)
    {
        return type switch
        {
            "basic" => new BasicWheatBurger(),
            "standard" => new StandardWheatBurger(),
            "premium" => new PremiumWheatBurger(),
            _ => throw new ArgumentException("Invalid type"),
        };
    }
}
