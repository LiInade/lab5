namespace PrototypeHomework;

public interface IMyCloneable<out T>
{
    T CloneTyped();
}
