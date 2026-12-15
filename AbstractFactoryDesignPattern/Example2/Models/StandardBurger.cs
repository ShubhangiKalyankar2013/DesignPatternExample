using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AbstractFactoryDesignPattern.Example2.Models;
internal class StandardBurger : IBurger
{
    public void Prepare()
    {
        Console.WriteLine("Preparing Standard Burger with bun, patty, cheese, and lettuce!");
    }
}
