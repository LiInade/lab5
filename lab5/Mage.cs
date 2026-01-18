namespace PrototypeHomework;

public class Mage : Character, IMyCloneable<Mage>, ICloneable
{
    public int Mana { get; }
    public string School { get; }

    public Mage(Guid id, string name, int level, int health, int mana, string school)
        : base(id, name, level, health)
    {
        Mana = mana;
        School = school;
    }

    public Mage(Mage source)
        : base(source)
    {
        Mana = source.Mana;
        School = source.School;
    }

    public virtual Mage CloneTyped() => new Mage(this);

    object ICloneable.Clone() => CloneTyped();
}
