using FactoryDesignPattern.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FactoryDesignPattern.FactoryMethod;
public interface IBurgerFactory
{
    IBurger CreateBurger(string type);
}
