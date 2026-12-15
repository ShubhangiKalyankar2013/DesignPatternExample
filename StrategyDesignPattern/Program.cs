namespace StrategyDesignPattern;

internal class Program
{
    static void Main(string[] args)
    {
       RoBot companionRobot = new CompanionRobot(new NormalTalk(), new NormalFly(), new NormalWalk());
        companionRobot.PerformTalk();
        companionRobot.PerformFly();
        companionRobot.PerformWalk();
        companionRobot.Projection();

        Console.WriteLine();

        RoBot normalRobot = new WorkerRobot(new NoTalk(), new NoFly(), new NoWalk());
        normalRobot.PerformTalk();
        normalRobot.PerformFly();
        normalRobot.PerformWalk();
        normalRobot.Projection();
    }
}
