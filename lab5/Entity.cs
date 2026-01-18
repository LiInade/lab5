namespace PrototypeHomework;

public class Entity : IMyCloneable<Entity>, ICloneable
{
    public Guid Id { get; }
    public string Name { get; }

    public Entity(Guid id, string name)
    {
        Id = id;
        Name = name;
    }

    public Entity(Entity source)
        : this(source.Id, source.Name)
    {
    }

    public virtual Entity CloneTyped() => new Entity(this);

    object ICloneable.Clone() => CloneTyped();
}
