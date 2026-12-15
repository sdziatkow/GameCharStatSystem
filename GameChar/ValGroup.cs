using System.Collections.Generic;
using GameChar.Vals;
namespace GameChar;

/// <summary>
/// Associated with a ValSubSet object.
/// </summary>
public class ValGroup
{
    private static readonly HashSet<ValGroup> _allGroups = new HashSet<ValGroup>();
    public static IEnumerable<ValGroup> All() => _allGroups;
    private static int _nextID = 100;
    private readonly string _groupName;
    private readonly int ID;
    public readonly ValSubSet ValSubSet;
    private ValGroup(string name, ValSubSet vSubSet)
    {
        ID = _nextID++;
        _groupName = name;
        ValSubSet = vSubSet;
        _allGroups.Add(this);
    }

    public override string ToString() => _groupName;
    public override int GetHashCode() => ID.GetHashCode();
    public override bool Equals(object obj)
    {
        if (obj is not ValGroup o) return false;
        return ID == o.ID;
    }

    public static readonly ValGroup Attr = new(
        nameof(Attr),
        ValSubSet.Limited
    );
    public static readonly ValGroup Vital = new(
        nameof(Vital),
        ValSubSet.Regenerating
    );
    public static readonly ValGroup Stat = new(
        nameof(Stat),
        ValSubSet.MinBounded
    );
}