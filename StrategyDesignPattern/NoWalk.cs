using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StrategyDesignPattern;

//concrete strategy implementation for walking behavior of robots
public class NoWalk : WalkableRobot
{
    public override void Walk()
    {
      Console.WriteLine("I cannot walk.");
    }
}
