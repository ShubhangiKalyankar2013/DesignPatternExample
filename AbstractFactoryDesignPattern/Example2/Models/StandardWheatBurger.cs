using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AbstractFactoryDesignPattern.Example2.Models;
internal class StandardWheatBurger : IBurger
{
    public void Prepare()
    {
        Console.WriteLine("Preparing Standard Wheat Burger with bun, patty, cheese, and lettuce!");
    }
}
