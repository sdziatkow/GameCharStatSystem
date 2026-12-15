namespace GameChar.Vals;

public interface IEnforcedVal
{
    public SetterEnforcer GetEnforcer();
    public double Set(double val);
    public double Get();
}