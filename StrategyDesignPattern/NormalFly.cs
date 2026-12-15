using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StrategyDesignPattern;
public class NormalFly : FlyableRobot
{
    public override void Fly()
    {
        Console.WriteLine("Flying normally.");
    }
}
