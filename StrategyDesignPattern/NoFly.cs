using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StrategyDesignPattern;

//concrete strategy for robots that cannot fly
public class NoFly : FlyableRobot
{
    public override void Fly()
    {
        Console.WriteLine("I cannot fly.");
    }
}
