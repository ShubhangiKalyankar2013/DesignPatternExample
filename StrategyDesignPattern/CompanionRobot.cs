using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StrategyDesignPattern;
public class CompanionRobot : RoBot
{
    public CompanionRobot(TalkableRobot talkBehavior, FlyableRobot flyBehavior, WalkableRobot walkBehavior) : base(talkBehavior, flyBehavior, walkBehavior)
    {
    }

    public override void Projection()
    {
        Console.WriteLine("Companion Robot is projecting a holographic image.");
    }
}
