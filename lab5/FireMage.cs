namespace PrototypeHomework;

public sealed class FireMage : Mage, IMyCloneable<FireMage>, ICloneable
{
    public int FirePower { get; }
    public bool HasPhoenix { get; }

    public FireMage(Guid id, string name, int level, int health, int mana, string school, int firePower, bool hasPhoenix)
        : base(id, name, level, health, mana, school)
    {
        FirePower = firePower;
        HasPhoenix = hasPhoenix;
    }

    public FireMage(FireMage source)
        : base(source)
    {
        FirePower = source.FirePower;
        HasPhoenix = source.HasPhoenix;
    }

    public FireMage CloneTyped() => new FireMage(this);

    object ICloneable.Clone() => CloneTyped();
}
