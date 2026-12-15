using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FactoryDesignPattern.Models;
internal class StandardWheatBurger : IBurger
{
    public void Prepare()
    {
        Console.WriteLine("Preparing Standard wheat burger");
    }
}
