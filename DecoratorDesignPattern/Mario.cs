namespace DecoratorDesignPattern;

//Concrete Component : defines an object to which additional responsibilities can be attached.
internal class Mario : ICharacter
{
    public string GetAbilities()
    {
        return "Mario";
    }
}
