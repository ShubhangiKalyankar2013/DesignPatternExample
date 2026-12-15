using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FactoryDesignPattern.Models;
public class StandardBurger : IBurger
{
    public void Prepare()
    {
        Console.WriteLine("Preparing standard burger with bun, patty and ketchup and lettuce");
    }
}
