using FactoryDesignPattern.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FactoryDesignPattern.SimpleFactory;
public class BurgerFactory
{
    public IBurger CreateBurger(string type)
    {
        if(type == "basic")
        {
            return new BasicBurger();
        }
        else if(type == "standard")
        {
            return new StandardBurger();
        }
        else if(type == "premium")
        {
            return new StandardBurger();
        }
        else
        {
            throw new ArgumentException("Invalid type");
        }
    }
}
