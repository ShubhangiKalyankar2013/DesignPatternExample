using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AbstractFactoryDesignPattern.Example2;
internal interface IMealFactory
{
    IBurger CreateBurger(string type);
    IGarlicBread CreateGarlicBrad(string type);
}
