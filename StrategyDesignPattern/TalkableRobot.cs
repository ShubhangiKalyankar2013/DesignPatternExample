using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StrategyDesignPattern;

//concrete strategy implementation for talking behavior of robots
public abstract class TalkableRobot
{
    public abstract void Talk();
}
