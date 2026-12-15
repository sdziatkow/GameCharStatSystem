namespace GameChar.Vals;

/// <summary>
/// Interface to expose operations on a bounded value set without exposing its inner workings.
/// </summary>
public interface IBoundedValSet
{
    public void ToMinAll();
    public void ToMaxAll();
    public void RegenAll();
    public void AddToAll(ValSubType t, double amnt);
}