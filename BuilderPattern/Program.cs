namespace BuilderPattern;

internal class Program
{
    static void Main(string[] args)
    {
        IComputerBuilder gamingBuilder = new GamingComputerBuilder();
        ComputerDirector computerDirector = new ComputerDirector(gamingBuilder);
        computerDirector.BuildComputer();
        Computer gamingComputer = computerDirector.GetComputer();
        Console.WriteLine("Gaming Computer Configuration:");
        Console.WriteLine(gamingComputer);

        // You can create other types of computers by implementing different builders
        IComputerBuilder officeBuilder = new OfficeComputerBuilder();
        computerDirector = new ComputerDirector(officeBuilder);
        computerDirector.BuildComputer();
        Computer officeComputer = computerDirector.GetComputer();
        Console.WriteLine("\nOffice Computer Configuration:");
        Console.WriteLine(officeComputer);
    }
}
