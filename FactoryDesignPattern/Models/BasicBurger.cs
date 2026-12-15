using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FactoryDesignPattern.Models;
public class BasicBurger : IBurger
{
    public void Prepare()
    {
        Console.WriteLine("Preparing basic burger with bun, patty and ketchup");
    }
}
