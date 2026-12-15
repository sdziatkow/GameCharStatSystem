using System;
namespace GameChar.Vals;


/// <summary>
/// Creates SubVal objects for SubValSet objects that are associated with ValType.Bounded
/// </summary>
public class BoundedSubValFactory : SubValFactory
{
    protected override SubVal MakeSubVal(ValSubType t)
    {
        return (t switch
        {
            ValSubType.Min => new SubVal(new MinEnforcer()),
            ValSubType.Max => new SubVal(new MaxEnforcer()),
            ValSubType.Current => new SubVal(new LimitedEnforcer()),
            ValSubType.Regen => new SubVal(new LimitedEnforcer()),
            _ => throw new ArgumentException()
        });
    }
}