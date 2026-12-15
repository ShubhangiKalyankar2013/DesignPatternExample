using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StrategyDesignPattern;

//startegy interface for walking behavior of robots
public abstract class WalkableRobot
{
    public abstract void Walk();
}
