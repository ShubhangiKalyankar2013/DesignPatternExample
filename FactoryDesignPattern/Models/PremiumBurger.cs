using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FactoryDesignPattern.Models;
internal class PremiumBurger : IBurger
{
    public void Prepare()
    {
        Console.WriteLine("Preparing Premium Burger with bun, patty and ketchup and cheese");
    }
}
