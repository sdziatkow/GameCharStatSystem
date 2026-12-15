namespace GameChar.Vals;

/// <summary>
/// Interface to expose operations on a bounded value without exposing its inner workings.
/// </summary>
public interface IBoundedVal
{
    public void ToMin();
    public void ToMax();
    public void AddTo(ValSubType t, double amnt);
    public void Regen() => AddTo(ValSubType.Current, Get(ValSubType.Regen));
    public double Get(ValSubType t);
}