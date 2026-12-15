using System.Collections.Frozen;
using System.Collections.Generic;
namespace GameChar.Vals;

/// <summary>
/// Associated with a Set of ValSubType objects that make up this ValSubSet
/// </summary>
public class ValSubSet
{
    private static readonly List<ValSubSet> _all = new List<ValSubSet>();
    public static IEnumerable<ValSubSet> All() => _all;
    private static int _nextID = 300;
    private readonly string _name;
    private readonly int ID;
    public readonly ValType Type;
    public readonly FrozenSet<ValSubType> SubTypes;
    protected ValSubSet(string name, ValType vType, FrozenSet<ValSubType> vTypes)
    {
        ID = _nextID++;
        _name = name;
        Type = vType;
        SubTypes = vTypes;
        _all.Add(this);
    }

    public static readonly ValSubSet MinBounded = new ValSubSet(nameof(MinBounded),
        ValType.Bounded,
        new HashSet<ValSubType>(
            [ValSubType.Min, ValSubType.Current]
        ).ToFrozenSet()
    );
    public static readonly ValSubSet MaxBounded = new ValSubSet(nameof(MaxBounded),
        ValType.Bounded,
        new HashSet<ValSubType>(
            [ValSubType.Current, ValSubType.Max]
        ).ToFrozenSet()
    );
    public static readonly ValSubSet Limited = new ValSubSet(nameof(Limited),
        ValType.Bounded,
        new HashSet<ValSubType>(
            [ValSubType.Min, ValSubType.Current, ValSubType.Max]
        ).ToFrozenSet()
    );
    public static readonly ValSubSet Regenerating = new ValSubSet(nameof(Regenerating),
        ValType.Bounded,
        new HashSet<ValSubType>(
            [ValSubType.Min, ValSubType.Current, ValSubType.Regen, ValSubType.Max]
        ).ToFrozenSet()
    );

    public override string ToString() => _name;
    public override int GetHashCode() => ID.GetHashCode();
    public override bool Equals(object obj)
    {
        if (obj is not ValSubSet o) return false;
        return ID == o.ID;
    }
}