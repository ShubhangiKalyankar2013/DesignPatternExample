namespace DecoratorDesignPattern;
internal class StarPowerUp : CharacterDecorator
{
    public StarPowerUp(ICharacter character) : base(character)
    {
    }
    public new string GetAbilities()
    {
        return _character.GetAbilities() + " + Star Power Up";
    }
}
