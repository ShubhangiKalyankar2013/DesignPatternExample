using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AbstractFactoryDesignPattern.Example2.Models;
internal class BasicWheatGarlicBread : IGarlicBread
{
    public void prepare()
    {
        Console.WriteLine("Preparing Basic Wheat Garlic Bread with butter and garlic!");
    }
}
