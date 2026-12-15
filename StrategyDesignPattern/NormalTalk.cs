using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StrategyDesignPattern;
public class NormalTalk : TalkableRobot
{
    public override void Talk()
    {
        Console.WriteLine("Talking normally.");
    }
}
