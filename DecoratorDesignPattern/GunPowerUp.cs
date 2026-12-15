namespace DecoratorDesignPattern;

//Concrete Decorator : GunPowerUp class extends the CharacterDecorator class and adds new responsibilities to the ICharacter object.
internal class GunPowerUp : CharacterDecorator
{
    public GunPowerUp(ICharacter character) : base(character)
    {
    }
    public new string GetAbilities()
    {
        return _character.GetAbilities() + " + Gun Power Up";
    }
}
