using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StrategyDesignPattern;

//strategy pattern implementation for walking behavior of robots
public class NormalWalk : WalkableRobot
{
    public override void Walk()
    {
        Console.WriteLine("Walking normally.");
    }
}
