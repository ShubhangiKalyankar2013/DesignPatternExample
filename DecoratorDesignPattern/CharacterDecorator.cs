namespace DecoratorDesignPattern;

//abstract decorator: CharacterDecorator class implements the ICharacter interface and has a reference to an ICharacter object.
//It delegates the GetAbilities() method call to the wrapped ICharacter object.
internal abstract class CharacterDecorator : ICharacter
{
    protected ICharacter _character { get; set; }

    public CharacterDecorator(ICharacter character)
    {
        _character = character;
    }

    public string GetAbilities()
    {
        return _character.GetAbilities();
    }
}
