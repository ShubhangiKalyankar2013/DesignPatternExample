using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StrategyDesignPattern;
public class RoBot
{
    private TalkableRobot _talkBehavior;
    private FlyableRobot _flyBehavior;
    private WalkableRobot _walkBehavior;

    public RoBot(TalkableRobot talkBehavior, FlyableRobot flyBehavior, WalkableRobot walkBehavior)
    {
        _talkBehavior = talkBehavior;
        _flyBehavior = flyBehavior;
        _walkBehavior = walkBehavior;
    }

    public void PerformTalk()
    {
        _talkBehavior.Talk();
    }

    public void PerformFly()
    {
        _flyBehavior.Fly();
    }

    public void PerformWalk()
    {
        _walkBehavior.Walk();
    }

    public virtual void Projection() { }
}
