using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AbstractFactoryDesignPattern.Example2.Models;
internal class BasicBurger : IBurger
{
    public void Prepare()
    {
        Console.WriteLine("Preparing Basic Burger with bun, patty, and ketchup!");
    }
}
