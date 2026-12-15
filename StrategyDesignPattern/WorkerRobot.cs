using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StrategyDesignPattern;
public class WorkerRobot : RoBot
{
    public WorkerRobot(TalkableRobot talkBehavior, FlyableRobot flyBehavior, WalkableRobot walkBehavior) : base(talkBehavior, flyBehavior, walkBehavior)
    {
    }

    public override void Projection()
    {
        Console.WriteLine("Worker Robot is projecting a blueprint.");
    }
}
