using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StrategyDesignPattern;
public class NoTalk : TalkableRobot
{
    public override void Talk()
    {
        Console.WriteLine("I cannot talk.");
    }
}
