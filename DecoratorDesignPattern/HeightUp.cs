namespace DecoratorDesignPattern;

//concrete decorator : HeightUp class extends the CharacterDecorator class and adds new behavior to the GetAbilities() method.
internal class HeightUp : CharacterDecorator
{
    public HeightUp(ICharacter character) : base(character)
    {
    }
    public new string GetAbilities()
    {
        return _character.GetAbilities() + " + Height Up";
    }
}

