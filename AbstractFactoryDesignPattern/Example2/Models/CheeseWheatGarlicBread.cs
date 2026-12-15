using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AbstractFactoryDesignPattern.Example2.Models;
internal class CheeseWheatGarlicBread : IGarlicBread
{
    public void prepare()
    {
        Console.WriteLine("Preparing Cheese Wheat Garlic Bread with extra cheese and butter!");
    }
}
