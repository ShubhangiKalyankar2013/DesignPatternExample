using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FactoryDesignPattern.Models;
public class BasicWheatBurger : IBurger
{
    public void Prepare()
    {
        Console.WriteLine("Preparing basic wheat burger with bun, patty and ketchup ");
    }
}
