namespace PrototypeHomework;

public class Character : Entity, IMyCloneable<Character>, ICloneable
{
    public int Level { get; }
    public int Health { get; }

    public Character(Guid id, string name, int level, int health)
        : base(id, name)
    {
        Level = level;
        Health = health;
    }

    public Character(Character source)
        : base(source)
    {
        Level = source.Level;
        Health = source.Health;
    }

    public virtual Character CloneTyped() => new Character(this);

    object ICloneable.Clone() => CloneTyped();
}
