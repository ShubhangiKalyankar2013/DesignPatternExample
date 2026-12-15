using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FactoryDesignPattern.Models;
public class PremiumWheatBurger : IBurger
{
    public void Prepare()
    {
        Console.WriteLine("Preparing premium wheat burger");
    }
}
