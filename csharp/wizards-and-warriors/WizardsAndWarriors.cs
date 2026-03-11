abstract class Character
{
    private string _characterType = string.Empty;
    private bool _vulnerable = false;  

    protected Character(string characterType)
    {
         _characterType = characterType; 
    }

    public abstract int DamagePoints(Character target);

    public virtual bool Vulnerable()
    {
        return _vulnerable; 
    }

    public override string ToString()
    {
        return $"Character is a {_characterType}"; 
    }
}

class Warrior : Character
{
    private const string _warriorDescription = "Warrior"; 
    public Warrior() : base(_warriorDescription)
    {
    }

    public override int DamagePoints(Character target)
    {
        return (target.Vulnerable() ? 10 : 6); 
    }
}

class Wizard : Character
{
    private const string _wizardDescription = "Wizard"; 
    private bool _hasPreparedSpell = false; 

    public Wizard() : base(_wizardDescription)
    {
    }

    public override int DamagePoints(Character target)
    {
        return (_hasPreparedSpell ? 12: 3); 
    }

    public void PrepareSpell()
    {
        _hasPreparedSpell = true; 
    }
    public override bool Vulnerable()
    {
        return !_hasPreparedSpell; 
    }
}
