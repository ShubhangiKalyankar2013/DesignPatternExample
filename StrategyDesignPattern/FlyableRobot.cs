using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StrategyDesignPattern;

//strategy interface for flying behavior of robots
public abstract class FlyableRobot
{
    public abstract void Fly();
}
