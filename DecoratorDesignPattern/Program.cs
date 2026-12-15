namespace DecoratorDesignPattern;

internal class Program
{
    static void Main(string[] args)
    {
       //create a Mario character
        ICharacter mario = new Mario();
        Console.WriteLine("Mario Abilities: " + mario.GetAbilities());

        //decorate Mario with a height upgrade power-up
        mario = new HeightUp(mario);
        Console.WriteLine("Mario Abilities after Height Up: " + mario.GetAbilities());

        //decorate mario with Gun power-up
        mario = new GunPowerUp(mario);
        Console.WriteLine("Mario Abilities after Gun Power Up: " + mario.GetAbilities());

        //decorate mario with star power-up
        mario = new StarPowerUp(mario);
        Console.WriteLine("Mario Abilities after Star Power Up: " + mario.GetAbilities());
    }
}
