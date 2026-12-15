using System;
namespace GameChar.Vals;

public class SubValSetFactory()
{
    public SubValSet MakeSubValSet(ValSubSet s)
    {
        return new SubValSet(s, MakeSubValFactory(s.Type));
    }
    private SubValFactory MakeSubValFactory(ValType t) => t switch
    {
        _ when t == ValType.Bounded => new BoundedSubValFactory(),
        _ => throw new ArgumentException()
    };
}